(ns hunter-room.server
  (:require [clojure.edn :as edn]
            [clojure.java.io :as io]
            [clojure.string :as str])
  (:import [java.io BufferedReader BufferedWriter InputStreamReader OutputStreamWriter]
           [java.net InetAddress InetSocketAddress ServerSocket Socket]
           [java.nio.charset StandardCharsets]
           [java.util.concurrent ArrayBlockingQueue ConcurrentHashMap]))

(def catalog
  (edn/read-string (slurp (io/resource "hunter_room/catalog.edn") :encoding "UTF-8")))

(def help
  "Команды: войти Имя · участники · расскажи про кабана · бот, сколько весит гаршнеп · егерь, документация МР-155 · покажи карточку кабана · выйти.")

(defn normalize-label [text]
  (->> (str/replace (str/lower-case text) "ё" "е")
       (re-seq #"[\p{L}\p{N}]+")
       (str/join " ")))

(defn entry-name [text]
  (let [label (normalize-label text)]
    (or (get-in catalog [:aliases label])
        (get-in catalog [:aliases (str/replace-first label #"^(ружье|карабин|винтовка|модель) " "")]))))

(defn short-question [command]
  (when-let [[_ prefix text]
             (re-matches #"(?iu)(расскажи\s+(?:про\s*|о\s+)|(?:сколько\s+весит|как\s+выглядит|где\s+обитает|когда\s+можно\s+охотиться\s+на|(?:когда|какой)\s+сезон(?:\s+у)?|какой\s+(?:тип|калибр)(?:\s+у)?|документация|руководство|паспорт)\s+)(.+)" command)]
    (when (entry-name text)
      (str (str/trim prefix) " " (str/trim text)))))

(defn parse-command [line]
  (let [[_ request command] (or (re-matches #"#([0-9]{1,9}) (.+)" line)
                                [nil nil line])
        lower (str/lower-case command)
        bare-question (short-question command)]
    (cond
      (str/blank? lower) [:ignore]
      (= lower "помощь") [:help]
      (= lower "выйти") [:quit]
      (= lower "участники") [:members]
      (re-matches #"(?iu)войти\s+.+" command)
      [:join (subs command 6)]
      (re-matches #"(?iu)(?:бот|(?:старший\s+)?егерь)[,:]?\s+.+" command)
      [:ask (str/trim (str/replace-first command #"(?iu)^(?:бот|(?:старший\s+)?егерь)[,:]?\s+" ""))]
      bare-question [:ask bare-question]
      (re-matches #"(?iu)покажи\s+\S+\s+.+" command)
      (if request
        (let [[_ field name] (re-matches #"(?iu)покажи\s+(\S+)\s+(.+)" command)]
          [:read request (str/lower-case field) (entry-name name)])
        [:ask command])
      (re-matches #"(?iu)обнови\s+\S+\s+[^:]+:.+" command)
      (let [[_ field name value] (re-matches #"(?iu)обнови\s+(\S+)\s+([^:]+):(.+)" command)
            key (keyword (str/lower-case field))]
        [:update key (entry-name name) (str/trim value)])
      (re-find #"(?iu)^(?:покажи|обнови|войти)(?:\s|$)" command) [:invalid (or request "0")]
      :else [:chat command])))

(defn message [event & fields]
  (str/join "\t" (cons event fields)))

(defn emit [state ids & lines]
  (update state :outbox into (map #(vector (vec ids) %) lines)))

(defn whisper [state id & lines]
  (apply emit state [id] lines))

(defn clients [state]
  (keys (:members state)))

(defn announce [state & lines]
  (apply emit state (clients state) lines))

(defn member-list [state]
  (apply message "MEMBERS" (sort (vals (:members state)))))

(defn disconnect [state id]
  (if-let [name (get-in state [:members id])]
    (let [next (update state :members dissoc id)]
      (announce next (message "SYSTEM" (str name " вышел из комнаты.")) (member-list next)))
    state))

(defn change-card [state id field key value]
  (let [card (get-in state [:cards key])]
    (cond
      (or (nil? card) (not (contains? (:facts card) field)) (str/blank? value))
      (whisper state id (message "ERROR" "Пример: обнови источник кабана: новый текст"))
      (> (count value) 250)
      (whisper state id (message "ERROR" "Уложитесь в 250 символов на поле карточки."))
      (= value (get-in card [:facts field]))
      (whisper state id (message "SYSTEM" "Значение уже сохранено."))
      :else
      (let [revision (inc (:revision card))
            next (-> state
                     (assoc-in [:cards key :facts field] value)
                     (assoc-in [:cards key :revision] revision))]
        (announce next (message "UPDATE" key revision (name field) (get-in state [:members id])))))))

(defn read-card [state id request section key]
  (let [{:keys [revision facts kind]} (get-in state [:cards key])
        field (keyword section)
        fields (or (get-in catalog [:bundles kind section])
                   (when (contains? facts field) [field]))]
    (if (seq fields)
      (apply whisper state id
             (concat (map #(message "FACT" request key revision (name %) (facts %)) fields)
                     [(message "DONE" request)]))
      (whisper state id (message "FAIL" request "Укажите название из каталога и существующий раздел карточки.")))))

(defn handle [state id [command a b c]]
  (let [name (get-in state [:members id])]
    (cond
      (= command :ignore) state
      (= command :help) (whisper state id (message "SYSTEM" help))
      (= command :join)
      (cond
        name (whisper state id (message "ERROR" "Вы уже в комнате."))
        (or (> (count a) 32) (not (re-matches #"[\p{L}\p{N}_.-]+(?: [\p{L}\p{N}_.-]+)*" a)))
        (whisper state id (message "ERROR" "Имя: 1–32 буквы, цифры, пробелы или знаки _ . -"))
        (some #(= (str/lower-case a) (str/lower-case %)) (vals (:members state)))
        (whisper state id (message "ERROR" "Это имя уже занято."))
        :else (let [next (assoc-in state [:members id] a)]
                (-> next
                    (whisper id (message "WELCOME" a))
                    (announce (message "SYSTEM" (str a " вошёл в комнату."))
                              (member-list next)))))
      (nil? name) (whisper state id (message "ERROR" "Сначала отправьте: войти Имя"))
      (= command :members) (whisper state id (member-list state))
      (= command :read) (read-card state id a b c)
      (= command :update) (change-card state id a b c)
      (= command :ask) (announce state (message "ASK" name a))
      (= command :invalid) (whisper state id (message "FAIL" a help))
      :else (announce state (message "CHAT" name a)))))

(defn new-state []
  (ref {:cards (:cards catalog) :members {} :outbox clojure.lang.PersistentQueue/EMPTY}))

(defn pop-event [state]
  (dosync
    (when-let [event (peek (:outbox @state))]
      (alter state update :outbox pop)
      event)))

(defn dispatch [state endpoints]
  (loop []
    (if-let [[ids line] (pop-event state)]
      (doseq [id ids]
        (when-let [{:keys [^Socket socket ^ArrayBlockingQueue queue]} (.get ^ConcurrentHashMap endpoints id)]
          (when-not (.offer queue line)
            (.close socket))))
      (Thread/sleep 10))
    (recur)))

(defn read-command [^BufferedReader reader]
  (when-let [line (.readLine reader)]
    (let [clean (str/trim (str/replace line #"[\p{Cc}]" " "))]
      (if (> (count clean) 1024) [:invalid "0"] (parse-command clean)))))

(defn writer-loop [^Socket socket ^ArrayBlockingQueue queue]
  (try
    (with-open [writer (BufferedWriter. (OutputStreamWriter. (.getOutputStream socket) StandardCharsets/UTF_8))]
      (loop []
        (when-not (.isClosed socket)
          (when-let [line (.poll queue 200 java.util.concurrent.TimeUnit/MILLISECONDS)]
            (.write writer (str line "\r\n"))
            (.flush writer))
          (recur))))
    (catch java.io.IOException _ (.close socket))))

(defn session [state ^ConcurrentHashMap endpoints ^Socket socket]
  (let [id (java.util.UUID/randomUUID)
        queue (ArrayBlockingQueue. 256)]
    (.setTcpNoDelay socket true)
    (.put endpoints id {:queue queue :socket socket})
    (.offer queue (message "SYSTEM" "Комната справочника · введите «войти Имя»."))
    (future (writer-loop socket queue))
    (try
      (with-open [reader (BufferedReader. (InputStreamReader. (.getInputStream socket) StandardCharsets/UTF_8))]
        (loop []
          (when-let [command (read-command reader)]
            (when-not (= :quit (first command))
              (dosync (alter state handle id command))
              (recur)))))
      (catch java.io.IOException _)
      (finally
        (.remove endpoints id)
        (.close socket)
        (dosync (alter state disconnect id))))))

(defn -main [& [port host]]
  (let [port (Integer/parseInt (or port "4781"))
        host (or host "127.0.0.1")
        state (new-state)
        endpoints (ConcurrentHashMap.)]
    (with-open [server (ServerSocket.)]
      (.bind server (InetSocketAddress. (InetAddress/getByName host) port))
      (future (dispatch state endpoints))
      (println (str "Hunter Room TCP " host ":" (.getLocalPort server)))
      (loop []
        (let [socket (.accept server)]
          (future (session state endpoints socket))
          (recur))))))
