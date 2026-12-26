// WhatType: which type does var choose?
var a = 10 / 4;
var b = 10 / 4.0;
var c = 'x';
var d = "x";
var e = 2.5m * 2;
var f = 3 > 2;
Console.WriteLine($"a: {a.GetType().Name} = {a}");
Console.WriteLine($"b: {b.GetType().Name} = {b}");
Console.WriteLine($"c: {c.GetType().Name} = {c}");
Console.WriteLine($"d: {d.GetType().Name} = {d}");
Console.WriteLine($"e: {e.GetType().Name} = {e}");
Console.WriteLine($"f: {f.GetType().Name} = {f}");
