//2-4 11
int a = 7;
int b = 3;
Console.WriteLine($"정수 나눗셈: {a} / {b} = {a / b}");
Console.WriteLine($"실수 나눗셈: {a} / {b} = {(float)a / b}");

//2-5 12
int korean = 88;
int math = 92;
int english = 85;
int sum = korean + math + english;
float avg = (float)sum / 3;
Console.WriteLine($"평균 점수: {avg}");

//2-6 13
char chA = 'B';
char chB = 'x';
char chC = '5';
Console.WriteLine($"문자: {chA}, ASCII 코드: {(int)chA}");
Console.WriteLine($"문자: {chB}, ASCII 코드: {(int)chB}");
Console.WriteLine($"문자: {chC}, ASCII 코드: {(int)chC}");

//2-7 14
Console.WriteLine($"'D' + 5 = '{(char)((int)'D' + 5)}' ({(int)'D' + 5})");
Console.WriteLine($"'9' - '0' = {(int)'9' - (int)'0'}");
Console.WriteLine($"'m' - 'a' = {(int)'m' - (int)'a'}");

//2-8 15
char symbol = '@';
float pi = 3.14159f;
double e = 2.718281828;
int year = 2024;
Console.WriteLine($"char: {symbol} ({sizeof(char)} 바이트)");
Console.WriteLine($"float: {pi} ({sizeof(float)} 바이트)");
Console.WriteLine($"double: {e} ({sizeof(double)} 바이트)");
Console.WriteLine($"int: {year} ({sizeof(int)} 바이트)");

//2-9 16
Console.WriteLine($"ASCII 72 = {(char)72}");
Console.WriteLine($"ASCII 97 = {(char)97}");
Console.WriteLine($"ASCII 49 = {(char)49}");

//2-10 17
Console.WriteLine($"문자 연산: '7' + '3' = {(char)('7' + '3')} ({'7' + '3'})");
Console.WriteLine($"숫자 변환 후 연산: 7 + 3 = {('7' - '0') + ('3' - '0')}");

//0530_1 18
int num = 10;
Console.WriteLine($"초기값: {num}");
Console.WriteLine($"5를 더한 후: {num += 5}");
Console.WriteLine($"3을 뺀 후: {num -= 3}");
Console.WriteLine($"2를 곱한 후: {num *= 2}");
Console.WriteLine($"4로 나눈 후: {num /= 4}");

//0530_2 19
int score = 85;
float bonus = 1.2f;
int penalty = 7;
Console.WriteLine($"원래 점수: {score}");
Console.WriteLine($"보너스 적용 후: {(int)(score * bonus)}");
score = (int)(score * bonus);
Console.WriteLine($"패널티 적용 후: {score -= penalty}");

//0530_3 20
int counter = 0;
Console.WriteLine($"초기 카운터: {counter}");
for (int i = 0; i < 3; i++)
{
    Console.WriteLine($"증가 {i + 1}: {++counter}");
}
for (int i = 0; i < 2; i++)
{
    Console.WriteLine($"감소 {i + 1}: {--counter}");
}