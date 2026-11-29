# Перевірки аргументів

[English](../guard-clauses.md) · [README](../../README.uk.md)

`Guard.NotNull(value)` повертає те саме посилання. За помилки правила викидають `ArgumentNullException`, `ArgumentOutOfRangeException` або `ArgumentException`. Якщо вираз аргументу має форму шляху до властивості, перевірка використає безпечне ім’я параметра. Для складного виразу передайте ім’я через `name`.
