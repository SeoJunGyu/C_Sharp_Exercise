//1-1 1
Console.WriteLine("홍길동, 01011111111, 이메일");

//1-2 2
int a = 10;
int b = 5;
Console.WriteLine($"덧셈 {a} + {b} = {a + b}");
Console.WriteLine($"뺄셈 {a} - {b} = {a - b}");
Console.WriteLine($"곱셈 {a} * {b} = {a * b}");
Console.WriteLine($"나눗셈 {a} / {b} = {a / b}");

//1-3 3
Console.WriteLine($"{123,5}"); //복합 형식 지정

//1-4 4
Console.WriteLine($"{45:D5}"); //표준 숫자 형식 문자열

//1-5 5
Console.WriteLine($"{123.456789:F3}"); //표준 숫자 형식 문자열

//1-6 6
Console.WriteLine($"{"Hello World"[0..5]}"); //인덱스 및 범위

//1-7 7
Console.WriteLine("제품 ID: {0}, 가격: {1}원, 수량: {2}개", "A001", 15000, 3); //복합 형식 지정

//2-1 8
int age = 25;
float weight = 65.8f;
Console.WriteLine($"나이: {age}");
Console.WriteLine($"몸무게: {weight}");

//2-2 9
Console.WriteLine("char 크기: {0}", sizeof(char));
Console.WriteLine("short 크기: {0}", sizeof(short));
Console.WriteLine("int 크기: {0}", sizeof(int));
Console.WriteLine("long long 크기: {0}", sizeof(long));
Console.WriteLine("float 크기: {0}", sizeof(float));
Console.WriteLine("double 크기: {0}", sizeof(double));

//2-3 10
uint count = 100;
short temperature = -15;
bool isSudent = true;
char grade = 'A';
Console.WriteLine($"개수: {count}");
Console.WriteLine($"온도: {temperature}");
Console.WriteLine($"학생 여부: {isSudent}");
Console.WriteLine($"학점: {grade}");