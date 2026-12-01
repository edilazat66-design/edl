
module Arithmetic

open System
open System.Globalization

// Проверка одного числа
let private validate value =
    if Double.IsNaN(value) || Double.IsInfinity(value) then
        Error "Некорректное число"
    elif value < 0.0 then
        Error "Отрицательные числа запрещены"
    else
        Ok value

// Проверка массива
let validateArray (values: string array) =
    if isNull values then
        Error "Массив не должен быть null"
    elif values.Length < 2 then
        Error "Нужно минимум два числа"
    else
        values
        |> Array.map (fun value ->
            if isNull value then
                Error "Обнаружено пустое значение null"
            else
                match Double.TryParse(
                    value,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture
                ) with
                | true, number -> validate number
                | false, _ -> Error "Обнаружены буквы или неправильные данные"
        )
        |> Array.fold (fun state item ->
            match state, item with
            | Ok acc, Ok value -> Ok (Array.append acc [| value |])
            | Error e, _ -> Error e
            | _, Error e -> Error e
        ) (Ok [||])

// 1. Сложение
let add a b =
    match validate a, validate b with
    | Ok x, Ok y -> Ok (x + y)
    | Error e, _ -> Error e
    | _, Error e -> Error e

// 2. Вычитание
let subtract a b =
    match validate a, validate b with
    | Ok x, Ok y -> Ok (x - y)
    | Error e, _ -> Error e
    | _, Error e -> Error e

// 3. Умножение
let multiply a b =
    match validate a, validate b with
    | Ok x, Ok y -> Ok (x * y)
    | Error e, _ -> Error e
    | _, Error e -> Error e

// 4. Деление
let divide a b =
    match validate a, validate b with
    | Ok _, Ok 0.0 -> Error "На ноль делить нельзя"
    | Ok x, Ok y -> Ok (x / y)
    | Error e, _ -> Error e
    | _, Error e -> Error e
