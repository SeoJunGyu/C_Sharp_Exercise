//0530_4 21
int a = 5;
int b = 5;
Console.WriteLine($"전위 증가: ++a = {++a}, a = {a}");
Console.WriteLine($"후위 증가: b++ = {b++}, b = {b}");

//0530_5 22
int student1 = 85;
int student2 = 92;
Console.WriteLine($"학생1: {student1}, 학생2: {student2}");
Console.WriteLine($"85 > 92: {(student1 > student2 ? 1 : 0)}");
Console.WriteLine($"85 < 92: {(student1 < student2 ? 1 : 0)}");
Console.WriteLine($"85 >= 92: {(student1 >= student2 ? 1 : 0)}");
Console.WriteLine($"85 <= 92: {(student1 <= student2 ? 1 : 0)}");
Console.WriteLine($"85 == 92: {(student1 == student2 ? 1 : 0)}");
Console.WriteLine($"85 != 92: {(student1 != student2 ? 1 : 0)}");

//0530_6 23
int age = 20, score = 95;
Console.WriteLine($"나이: {age}, 성적: {score}");
Console.WriteLine($"장학금 자격: {(age >= 18 && score >= 90 ? 1 : 0)} ({(age >= 18 && score >= 90 ? "있음" : "없음")})");
age = 17; score = 95;
Console.WriteLine($"나이: {age}, 성적: {score}");
Console.WriteLine($"장학금 자격: {(age >= 18 && score >= 90 ? 1 : 0)} ({(age >= 18 && score >= 90 ? "있음" : "없음")})");
age = 20; score = 85;
Console.WriteLine($"나이: {age}, 성적: {score}");
Console.WriteLine($"장학금 자격: {(age >= 18 && score >= 90 ? 1 : 0)} ({(age >= 18 && score >= 90 ? "있음" : "없음")})");

//0530_7 24
bool isVip = true; int amount = 50000;
Console.WriteLine($"VIP: {(isVip ? 1 : 0)}, 구매금액: {amount}");
Console.WriteLine($"특별 할인: {(isVip || amount >= 100000 ? 1 : 0)} ({(isVip || amount >= 100000 ? "적용" : "미적용")})");
isVip = false; amount = 120000;
Console.WriteLine($"VIP: {(isVip ? 1 : 0)}, 구매금액: {amount}");
Console.WriteLine($"특별 할인: {(isVip || amount >= 100000 ? 1 : 0)} ({(isVip || amount >= 100000 ? "적용" : "미적용")})");
isVip = false; amount = 80000;
Console.WriteLine($"VIP: {(isVip ? 1 : 0)}, 구매금액: {amount}");
Console.WriteLine($"특별 할인: {(isVip || amount >= 100000 ? 1 : 0)} ({(isVip || amount >= 100000 ? "적용" : "미적용")})");

//0530_8 25
bool isError = true;
bool isConnected = false;
Console.WriteLine($"에러 상태: {(isError ? 1 : 0)}");
Console.WriteLine($"연결 상태: {(isConnected ? 1 : 0)}");
Console.WriteLine($"연결 상태: {(!isError ? 1 : 0)}");
Console.WriteLine($"연결 상태: {(!isConnected ? 1 : 0)}");
Console.WriteLine($"연결 상태: {(!isError && isConnected ? 1 : 0)}");

//0530_9 26
int result1 = 5 + 3 * 2;
int result2 = (5 + 3) * 2;
bool result3 = 10 > 5 && 3 < 7;
bool result4 = (10 > 5) && (3 < 7);
Console.WriteLine($"5 + 3 * 2 = {result1}");
Console.WriteLine($"(5 + 3) * 2 = {result2}");
Console.WriteLine($"10 > 5 && 3 < 7 = {(result3 ? 1 : 0)}");
Console.WriteLine($"(10 > 5) && (3 < 7) = {(result4 ? 1 : 0)}");

//0530_10 27
int midterm = 85, final = 90, sum = 0;
Console.WriteLine($"중간고사: {midterm}, 기말고사: {final}");
Console.WriteLine($"총점: {midterm + final}");
Console.WriteLine($"평균: {(midterm+final) / 2.0}");
Console.WriteLine($"중간고사 80점 이상: {(midterm >= 80 ? 1 : 0)}");
Console.WriteLine($"기말고사 80점 이상: {(final >= 80 ? 1 : 0)}");
Console.WriteLine($"우수학생 여부: {(((midterm + final) / 2.0 >= 85) && (final >= 80) && (midterm >= 80) ? 1 : 0) }");

//0530_2_1 28
Console.WriteLine("두 정수를 입력하세요:");
int[] intArr = new int[2];
intArr[0] = int.Parse(Console.ReadLine());
intArr[1] = int.Parse(Console.ReadLine());
Console.WriteLine($"{intArr[0]} + {intArr[1]} = {intArr[0] + intArr[1]}");
Console.WriteLine($"{intArr[0]} - {intArr[1]} = {intArr[0] - intArr[1]}");
Console.WriteLine($"{intArr[0]} * {intArr[1]} = {intArr[0] * intArr[1]}");
Console.WriteLine($"{intArr[0]} / {intArr[1]} = {(float)intArr[0] / intArr[1]}");

//0530_2_2 29
Console.Write("정수를 입력하세요:");
int inttmp = int.Parse(Console.ReadLine());
Console.Write("실수를  입력하세요:");
float floattmp = float.Parse(Console.ReadLine());
Console.Write("문자를   입력하세요:");
char chartmp = char.Parse(Console.ReadLine());
Console.WriteLine($"입력받은 정수: {inttmp}");
Console.WriteLine($"입력받은 실수: {floattmp:F2}");
Console.WriteLine($"입력받은 문자: {chartmp}");
Console.WriteLine($"입력받은 문자의 ASCII 코드: {(int)chartmp}");

//0530_2_3 30
Console.Write("학생 이름을 입력하세요: ");
string name = Console.ReadLine();
Console.Write("국어 점수를 입력하세요: ");
int korean = int.Parse(Console.ReadLine());
Console.Write("영어 점수를 입력하세요: ");
int english = int.Parse(Console.ReadLine());
Console.Write("수학 점수를 입력하세요: ");
int math = int.Parse(Console.ReadLine());
Console.WriteLine("\n=== 성적표 ===");
Console.WriteLine($"이름 : {name}");
Console.WriteLine($"국어 : {korean}점");
Console.WriteLine($"영어 : {english}점");
Console.WriteLine($"수학 : {math}점");
Console.WriteLine($"총점 : {korean + english + math}점");
Console.WriteLine($"평균 : {(korean + english + math) / 3.0f:F2}점");

