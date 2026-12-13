// Шаг 7

// Console.WriteLine("Банковский счёт");

// double balance = 1000;
// Console.WriteLine($"Начальный баланс: {balance}");

// balance += 500;
// Console.WriteLine($"После пополнения на 500: {balance}");

// balance -= 200;
// Console.WriteLine($"После покупки на 200: {balance}");

// balance *= 1.05;
// Console.WriteLine($"После начисления 5%: {balance}");

// balance /= 2;
// Console.WriteLine($"После деления пополам: {balance}");




// Шаг 9

// Console.WriteLine();
// Console.WriteLine("Постфикс vs префикс");

// int lessonNumber = 1;
// Console.WriteLine($"lessonNumber++ выводит: {lessonNumber++}");
// Console.WriteLine($"После этого lessonNumber = {lessonNumber}");

// int weekNumber = 1;
// Console.WriteLine($"++weekNumber выводит: {++weekNumber}");
// Console.WriteLine($"После этого weekNumber = {weekNumber}");

// Console.WriteLine();
// Console.WriteLine("Практическая ловушка");

// int attempts = 0;
// Console.WriteLine($"Попытка №{++attempts}");
// Console.WriteLine($"Попытка №{++attempts}");
// Console.WriteLine($"Всего попыток: {attempts}");




// Шаг 11

// Console.WriteLine();
// Console.WriteLine("Операторы сравнения");

// double myGrade = 4.6;
// double passingGrade = 4.0;
// int myAge = 20;
// int votingAge = 18;
// bool isPassing = myGrade >= passingGrade;
// bool isExactAge = myAge == votingAge;
// bool canVote = myAge >= votingAge;
// bool isNotFailing = myGrade != 2.0;

// Console.WriteLine($"Балл {myGrade} >= {passingGrade}: {isPassing}");
// Console.WriteLine($"Возраст {myAge} == {votingAge}: {isExactAge}");
// Console.WriteLine($"Возраст {myAge} >= {votingAge} (может голосовать): {canVote}");
// Console.WriteLine($"Балл {myGrade} != 2.0 (не двойка): {isNotFailing}");







// Шаг 13

// Console.WriteLine();
// Console.WriteLine("Логические операторы");

// bool hasPassingGrade = true;
// bool hasAttendance = false;
// bool hasDebt = true;

// bool canGetScholarship = hasPassingGrade && hasAttendance;
// bool canRetakeExam = hasPassingGrade || hasAttendance;
// bool isDebtFree = !hasDebt;
// Console.WriteLine($"Может получить стипендию (оценка И посещаемость): {canGetScholarship}");
// Console.WriteLine($"Может пересдать (оценка ИЛИ посещаемость): {canRetakeExam}");
// Console.WriteLine($"Нет долгов: {isDebtFree}");






// Шаг 15

// Console.WriteLine();
// Console.WriteLine("Короткое замыкание");

// bool CheckAndPrint(string label, bool value) {
//     Console.WriteLine($"  Вычисляется: {label}");
//     return value;
// }

// Console.WriteLine("Проверяем && (первый операнд false):");
// bool resultAnd = CheckAndPrint("A", false) && CheckAndPrint("B", true);
// Console.WriteLine($"Результат: {resultAnd}");

// Console.WriteLine();
// Console.WriteLine("Проверяем || (первый операнд true):");
// bool resultOr = CheckAndPrint("C", true) || CheckAndPrint("D", false);
// Console.WriteLine($"Результат: {resultOr}");



// Шаг 17

// Console.WriteLine();
// Console.WriteLine("Приоритет операций");

// int resultNoParens = 2 + 3 * 4;
// int resultWithParens = (2 + 3) * 4;
// Console.WriteLine($"2 + 3 * 4        = {resultNoParens}");
// Console.WriteLine($"(2 + 3) * 4      = {resultWithParens}");

// bool logicResult = 5 > 3 && 2 < 4 || false;
// bool logicResultParens = (5 > 3 && 2 < 4) || false;
// Console.WriteLine($"5>3 && 2<4 || false      = {logicResult}");
// Console.WriteLine($"(5>3 && 2<4) || false    = {logicResultParens}");





// Шаг 19

// Console.WriteLine();
// Console.WriteLine("Приёмная комиссия");

// Console.Write("Введите средний балл аттестата: ");
// double averageGrade = double.Parse(Console.ReadLine());

// Console.Write("Введите баллы за экзамен (0-100): ");
// int examScore = int.Parse(Console.ReadLine());

// Console.Write("Есть льгота? (1 - да, 0 - нет): ");
// int benefitInput = int.Parse(Console.ReadLine());
// bool hasBenefit = (benefitInput == 1);

// bool hasGoodCertificate = averageGrade >= 4.0;

// bool hasGoodExam = examScore >= 60;

// bool isEligibleByRules = hasGoodCertificate && hasGoodExam || hasBenefit;

// double totalScore = averageGrade * 10;
// totalScore += examScore;

// Console.WriteLine();
// Console.WriteLine("Результат:");
// Console.WriteLine($"Хороший аттестат (>= 4.0): {hasGoodCertificate}");
// Console.WriteLine($"Хороший экзамен (>= 60): {hasGoodExam}");
// Console.WriteLine($"Льгота: {hasBenefit}");
// Console.WriteLine($"Проходит по правилам: {isEligibleByRules}");
// Console.WriteLine($"Итоговый балл: {totalScore}");






// Самостоятельные задания

// Задание 1

// Console.WriteLine("Введите целое число: ");
// int n = int.Parse(Console.ReadLine());

// bool isEven  = n % 2 == 0;

// Console.WriteLine(isEven);



// Задание 2

// Console.WriteLine("Пример 1: ");
// int n = 3;
// Console.WriteLine($"На столе яблок: {n++}"); 
// Console.WriteLine($"А теперь яблок: {n}"); 
// Console.WriteLine();


// Console.WriteLine("Пример 2: ");
// int s = 2;
// int total = ++s + 5; 
// Console.WriteLine($"Всего коробок: {s}");
// Console.WriteLine($"Итоговая сумма: {total}");
// Console.WriteLine();


// Console.WriteLine("Пример 3: ");
// int a = 1;
// if (a-- > 0) 
// {
//     Console.WriteLine("Игрок выжил");
// }
// Console.WriteLine($"Осталось здоровья: {a}");


// x++ cначала отдает старое значение, потом увеличивает.
// ++x cначала увеличивает, потом отдает новое значение.







// Задание 3

// Console.WriteLine("Введите сумму покупки: ");
// double purchaseAmount = double.Parse(Console.ReadLine());

// Console.WriteLine("Есть карта постоянного клиента? (1 - да, 0 - нет): ");
// int cardInput = int.Parse(Console.ReadLine());
// bool hasCard = (cardInput == 1);

// Console.WriteLine("Введите количество товаров в чеке: ");
// int itemsCount = int.Parse(Console.ReadLine());

// bool isBigPurchase = purchaseAmount >= 3000;
// bool isManyItems = itemsCount >= 3;

// bool eligibleForDiscount = (isBigPurchase && isManyItems) || hasCard;

// Console.WriteLine();
// Console.WriteLine("--- Результаты проверки ---");
// Console.WriteLine($"Сумма покупки >= 3000: {isBigPurchase}");
// Console.WriteLine($"Товаров в чеке >= 3: {isManyItems}");
// Console.WriteLine($"Есть карта постоянного клиента: {hasCard}");
// Console.WriteLine($"Получает скидку: {eligibleForDiscount}");