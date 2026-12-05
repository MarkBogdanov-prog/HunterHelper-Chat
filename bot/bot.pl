:- encoding(utf8).
:- use_module(library(socket)).
:- use_module(library(readutil)).
:- use_module(library(dcg/basics), [string_without//2]).
:- use_module(library(ordsets)).
:- use_module(library(heaps)).
:- use_module(library(assoc)).
:- use_module(library(apply)).
:- use_module(library(lists)).
:- use_module(library(error)).
:- use_module(library(time)).
:- include('catalog_grammar.pl').
:- dynamic known/4, current_revision/2.
:- initialization(main, main).

% Формат протокола и учебные фразы обрабатываются разными DCG.
field(Text) --> string_without([9], Codes), { string_codes(Text, Codes) }.
tab --> [9].
line(update(Animal, Revision)) -->
    "UPDATE", tab, field(Animal), tab, field(Rev), tab, field(_), tab, field(_),
    { number_string(Revision, Rev) }.
line(fact(Id, Animal, Revision, Kind, Value)) -->
    "FACT", tab, field(Id), tab, field(Animal), tab, field(Rev), tab, field(Kind), tab, field(Value),
    { number_string(Revision, Rev) }.
line(done(Id)) --> "DONE", tab, field(Id).
line(fail(Id, Reason)) --> "FAIL", tab, field(Id), tab, field(Reason).
line(ask(Name, Text)) --> "ASK", tab, field(Name), tab, field(Text).
line(welcome(Name)) --> "WELCOME", tab, field(Name).
line(error(Text)) --> "ERROR", tab, field(Text).

question(Type, Entry, Fields) --> overview, named(Type, Entry),
    { catalog_bundle(Type, "обзор", Fields) }.
question(Type, Entry, Fields) --> ["покажи","карточку"], named(Type, Entry),
    { catalog_bundle(Type, "карточку", Fields) }.
question(Type, Entry, Fields) --> ["покажи","календарь"], named(Type, Entry),
    { catalog_bundle(Type, "календарь", Fields) }.
question(Type, Entry, Fields) --> action, field_name(Field), named(Type, Entry), suffix(Extra),
    { sort([Field|Extra], Fields) }.
question(Type, Entry, [Field]) --> field_name(Field), optional_of, named(Type, Entry).
question("животное", Entry, ["сезон"]) -->
    ["когда","можно","охотиться","на"], named("животное", Entry).
question("животное", Entry, ["сезон"]) -->
    ["когда","сезон"], optional_of, named("животное", Entry).
question("животное", Entry, ["сезон"]) -->
    ["какой","сезон"], optional_of, named("животное", Entry).
question("оружие", Entry, [Field]) --> ["какой"], field_name(Field), optional_of, named("оружие", Entry).
question("животное", Entry, ["масса"]) --> ["сколько","весит"], named("животное", Entry).
question("животное", Entry, ["внешность"]) --> ["как","выглядит"], named("животное", Entry).
question("животное", Entry, ["повадки"]) --> ["где","обитает"], named("животное", Entry).
question("животное", Entry, ["книга"]) -->
    ["что","говорится","в","книге"], optional_of, named("животное", Entry).

overview --> ["расскажи","про"].
overview --> ["расскажи","о"].
action --> ["покажи"].
action --> ["расскажи","о"].
action --> ["расскажи","про"].
optional_of --> ["про"].
optional_of --> ["о"].
optional_of --> ["у"].
optional_of --> ["для"].
optional_of --> [].
field_name("внешность") --> ["внешний","вид"].
field_name("внешность") --> ["внешность"].
field_name("масса") --> ["вес"].
field_name("масса") --> ["масса"].
field_name("повадки") --> ["повадки"].
field_name("повадки") --> ["повадках"].
field_name("повадки") --> ["среда","обитания"].
field_name("следы") --> ["следы"].
field_name("книга") --> ["по","книге"].
field_name("книга") --> ["книга"].
field_name("книга") --> ["книгу"].
field_name("сезон") --> ["сезон"].
field_name("сезон") --> ["сезоне"].
field_name("районы") --> ["районы"].
field_name("районы") --> ["угодья"].
field_name("ограничения") --> ["ограничения"].
field_name("ограничения") --> ["федеральные","ограничения"].
field_name("тип") --> ["тип"].
field_name("описание") --> ["описание"].
field_name("калибр") --> ["калибр"].
field_name("документация") --> ["документация"].
field_name("документация") --> ["руководство"].
field_name("документация") --> ["паспорт"].
field_name("источник") --> ["источник"].
field_name("источник") --> ["источнике"].
suffix(["источник"]) --> ["и","укажи","источник"].
suffix(["источник"]) --> ["и","покажи","источник"].
suffix(["источник"]) --> ["и","источник"].
suffix([]) --> [].

entry_prefix --> ["ружье"].
entry_prefix --> ["карабин"].
entry_prefix --> ["винтовка"].
entry_prefix --> ["модель"].
entry_prefix --> [].
named(Type, Entry) --> entry_prefix, entry_words(Type, Entry).
entry_words(Type, Entry, Input, Rest) :-
    catalog_alias(Type, Entry, Words),
    append(Words, Rest, Input).

words([Word|Tail]) --> [C], { code_type(C, alnum), ! }, word_codes(Cs),
    { string_codes(Word, [C|Cs]) }, words(Tail).
words(Tail) --> [_], !, words(Tail).
words([]) --> [].
word_codes([C|Cs]) --> [C], { code_type(C, alnum), ! }, word_codes(Cs).
word_codes([]) --> [].
plain_e(1105, 1077) :- !.
plain_e(C, C).

parse_question(Text, Type, Entry, Fields) :-
    string_lower(Text, Lower), string_codes(Lower, Codes), maplist(plain_e, Codes, Plain),
    phrase(words(Original), Plain),
    ( Original = ["расскажи", Combined|Rest], string_concat("про", Name, Combined), Name \= "" ->
        Tokens = ["расскажи","про",Name|Rest]
    ; Tokens = Original
    ),
    phrase(question(Type, Entry, Requested), Tokens),
    sort(Requested, Fields),
    catalog_bundle(Type, "карточку", Available),
    ord_subset(Fields, Available).

% Стоимость запроса 10 + число полей в ответе. Переход добавляет
% известные поля. Эвристика учитывает нижнюю границу числа запросов и полей.
command(Type, Name, Fields) :-
    catalog_bundle(Type, Name, Fields).
command(Type, Field, [Field]) :-
    catalog_bundle(Type, "карточку", Fields),
    member(Field, Fields).

lower_bound(Type, Required, Seen, Bound) :-
    ord_subtract(Required, Seen, Missing),
    length(Missing, Count),
    catalog_bundle(Type, "карточку", AllFields),
    length(AllFields, Max),
    Bound is 10*((Count+Max-1)//Max) + Count.

plan(Type, Seen, Required, Plan) :-
    empty_heap(Q0), empty_assoc(Best0),
    lower_bound(Type, Required, Seen, H),
    add_to_heap(Q0, H, visit(Seen, 0, []), Q),
    put_assoc(Seen, Best0, 0, Best),
    search(Type, Q, Best, Required, Reversed),
    reverse(Reversed, Plan).

search(Type, Q, Best, Required, Plan) :-
    get_from_heap(Q, _, visit(Seen, Cost, Path), Q0),
    get_assoc(Seen, Best, BestCost),
    ( Cost > BestCost ->
        search(Type, Q0, Best, Required, Plan)
    ; ord_subset(Required, Seen) ->
        Plan = Path
    ; findall(step(Verb, Next, NextCost),
              ( command(Type, Verb, Fields),
                ord_union(Seen, Fields, Next),
                Next \== Seen,
                length(Fields, N),
                NextCost is Cost+10+N ),
              Steps),
      foldl(enqueue(Type, Required, Path), Steps, Q0-Best, Q1-Best1),
      search(Type, Q1, Best1, Required, Plan)
    ).

enqueue(Type, Required, Path, step(Verb, Next, Cost), Q-Best, Q1-Best1) :-
    ( get_assoc(Next, Best, Old), Old =< Cost ->
        Q1 = Q, Best1 = Best
    ; put_assoc(Next, Best, Cost, Best1),
      lower_bound(Type, Required, Next, H),
      Priority is Cost+H,
      add_to_heap(Q, Priority, visit(Next, Cost, [Verb|Path]), Q1)
    ).

note_revision(Animal, Revision) :-
    ( current_revision(Animal, Old), Old >= Revision -> true
    ; retractall(known(Animal, _, _, _)),
      retractall(current_revision(Animal, _)),
      assertz(current_revision(Animal, Revision))
    ).

accept_fact(Animal, Revision, Kind, Value) :-
    note_revision(Animal, Revision),
    ( current_revision(Animal, Revision) ->
        retractall(known(Animal, Revision, Kind, _)),
        assertz(known(Animal, Revision, Kind, Value))
    ; true
    ).

read_event(In, Event) :-
    read_line_to_string(In, Line),
    ( Line == end_of_file -> throw(connection_closed)
    ; string_codes(Line, Codes),
      ( phrase(line(Parsed), Codes) -> Event = Parsed ; Event = other )
    ).

send(Out, Format, Args) :-
    format(Out, Format, Args), flush_output(Out).

await_welcome(In, Name) :-
    read_event(In, Event),
    ( Event = welcome(Name) -> true
    ; Event = error(Text) -> throw(join_failed(Text))
    ; await_welcome(In, Name)
    ).

% Пока идёт запрос, события обновления применяются сразу, а вопросы
% сохраняются во входной очереди и разбираются после текущего ответа.
await_reply(In, Id, Pending0, Pending) :-
    read_event(In, Event),
    ( Event = done(Id) -> Pending = Pending0
    ; Event = fail(Id, Reason) -> throw(server_failed(Reason))
    ; Event = fact(Id, Animal, Revision, Kind, Value) ->
        accept_fact(Animal, Revision, Kind, Value),
        await_reply(In, Id, Pending0, Pending)
    ; Event = update(A, R) ->
        note_revision(A, R), await_reply(In, Id, Pending0, Pending)
    ; Event = ask(_, _) ->
        append(Pending0, [Event], Pending1), await_reply(In, Id, Pending1, Pending)
    ; await_reply(In, Id, Pending0, Pending)
    ).

fetch(In, Out, Animal, Verb, Pending0, Pending) :-
    flag(request_id, Number, Number+1),
    number_string(Number, Id),
    send(Out, "#~s покажи ~s ~s~n", [Id, Verb, Animal]),
    call_with_time_limit(8, await_reply(In, Id, Pending0, Pending)).

resolve(In, Out, Type, Animal, Required, Budget, Pending0, Pending, Parts) :-
    findall(K, known(Animal, _, K, _), Keys),
    sort(Keys, Seen),
    plan(Type, Seen, Required, Plan),
    ( Plan = [] ->
        maplist(part(Animal), Required, Parts), Pending = Pending0
    ; Budget > 0 ->
        Plan = [Verb|_],
        format(user_error, "A*: ~s, известны ~w, план ~w~n", [Animal, Seen, Plan]),
        fetch(In, Out, Animal, Verb, Pending0, Pending1),
        Remaining is Budget-1,
        resolve(In, Out, Type, Animal, Required, Remaining, Pending1, Pending, Parts)
    ; throw(server_failed("Карточка меняется. Повторите вопрос."))
    ).

part(Entry, Field, Text) :-
    known(Entry, _, Field, Value),
    ( field_title(Field, Title) -> true ; Title = Field ),
    format(string(Text), "~s: ~s", [Title, Value]).

field_title("название","Карточка").
field_title("внешность","Внешний вид").
field_title("масса","Масса").
field_title("повадки","Среда обитания и повадки").
field_title("следы","Следы").
field_title("книга","По книге «Легенды охоты»").
field_title("сезон","Сезон и разрешение").
field_title("районы","Районы").
field_title("ограничения","Федеральные ограничения").
field_title("тип","Тип").
field_title("описание","Описание").
field_title("калибр","Калибр").
field_title("документация","Документация").
field_title("источник","Источник").

% Длинную справку посылаем несколькими совместимыми с прежним клиентом
% сообщениями. Ссылки остаются целыми.
send_wrapped(Out, Name, Reply) :-
    split_string(Reply, " ", " ", Words),
    reply_words(Out, Name, Words, "").

reply_words(Out, Name, [], Acc) :-
    send(Out, "@~s — ~s~n", [Name, Acc]).
reply_words(Out, Name, [Word|Tail], Acc) :-
    ( Acc = "" -> Next=Word ; atomics_to_string([Acc,Word], " ", Next) ),
    string_length(Next, Size),
    ( Size =< 850 ; Acc = "" ), !,
    reply_words(Out, Name, Tail, Next).
reply_words(Out, Name, [Word|Tail], Acc) :-
    send(Out, "@~s — ~s~n", [Name, Acc]),
    reply_words(Out, Name, Tail, Word).

answer(In, Out, Name, Text, Pending0, Pending) :-
    ( parse_question(Text, Type, Entry, Required) ->
        catch(resolve(In, Out, Type, Entry, Required, 8, Pending0, Pending, Parts),
              server_failed(Reason),
              (Pending=Pending0, Parts=[Reason])),
        ( Required = [_] -> ReplyParts=Parts
        ; select(Card,Parts,Other), sub_string(Card,0,9,_,"Карточка:") -> ReplyParts=[Card|Other]
        ; ReplyParts=Parts
        ),
        atomics_to_string(ReplyParts, " · ", Reply)
    ; Pending = Pending0,
      Reply = "Примеры: расскажи про гаршнепа; егерь, сколько весит кабан; бот, документация МР-155. Полная справка: бот, покажи карточку гаршнепа."
    ),
    send_wrapped(Out, Name, Reply).

chat_loop(In, Out, Queue) :-
    ( Queue = [Event|Rest] -> true ; read_event(In, Event), Rest=[] ),
    ( Event = ask(Name, Text) -> answer(In, Out, Name, Text, Rest, Next)
    ; Event = update(A, R) -> note_revision(A, R), Next=Rest
    ; Next=Rest
    ),
    chat_loop(In, Out, Next).

run(Host, Port, Name) :-
    tcp_connect(Host:Port, StreamPair, []),
    setup_call_cleanup(
        (stream_pair(StreamPair, In, Out), set_stream(In, encoding(utf8)), set_stream(Out, encoding(utf8))),
        (send(Out, "войти ~s~n", [Name]), call_with_time_limit(8, await_welcome(In, Name)),
         format(user_error, "Бот подключён как ~s~n", [Name]), chat_loop(In, Out, [])),
        close(StreamPair, [force(true)])).

main :-
    current_prolog_flag(argv, Args),
    ( Args=[Host, PortAtom, NameAtom] ->
        atom_number(PortAtom, Port), atom_string(NameAtom, Name)
    ; Args=[] -> Host='127.0.0.1', Port=4781, Name="Старший егерь"
    ; writeln(user_error, "Запуск: swipl bot.pl -- HOST PORT NAME"), halt(2)
    ),
    catch(run(Host, Port, Name), Error,
          ( print_message(error, Error), halt(1) )).
