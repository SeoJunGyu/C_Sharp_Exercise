using System.Xml.Linq;
using static System.Formats.Asn1.AsnWriter;
//0530_2_4 31
Console.Write("상품명을 입력하세요: ");
string name = Console.ReadLine();
Console.Write("단가를 입력하세요: ");
int price = int.Parse(Console.ReadLine());
Console.Write("수량을 입력하세요: ");
int count = int.Parse(Console.ReadLine());
Console.WriteLine("\n=== 구매 내역 ===");
Console.WriteLine($"상품명 : {name}");
Console.WriteLine($"단가 : {price}원");
Console.WriteLine($"수량 : {count}개");
Console.WriteLine($"총 금액 : {price * count}원");
Console.WriteLine($"할인 금액(10%) : {price * count * 0.1f}원");

//0530_2_5 32
Console.Write("나이를 입력하세요: ");
int age = int.Parse(Console.ReadLine());
Console.Write("키를 입력하세요(cm): ");
float height = float.Parse(Console.ReadLine());
Console.Write("몸무게를 입력하세요(kg): ");
float weight = float.Parse(Console.ReadLine());
Console.Write("성별을 입력하세요(M/F): ");
string sex = Console.ReadLine();
Console.Write("이름을 입력하세요: ");
string name2 = Console.ReadLine();
Console.WriteLine("\n=== 개인 정보 요약 ===");
Console.WriteLine($"이름: {name2}");
Console.WriteLine($"나이: {age}세");
Console.WriteLine($"성별: {sex}");
Console.WriteLine($"키: {height:F2}cm");
Console.WriteLine($"몸무게: {weight:F2}kg");
Console.WriteLine($"BMI: {(weight / ((height / 100.0f) * (height / 100.0f))):F2}");

//0530_3_1 33
Console.Write("정수를 입력하세요 : ");
int num = int.Parse(Console.ReadLine());
if (num > 0)
{
    Console.WriteLine($"{num}은 양수입니다.");
}
else if (num == 0)
{
    Console.WriteLine($"{num}은 0입니다.");
}
else
{
    Console.WriteLine($"{num}은 음수입니다.");
}

//0530_3_2 34
Console.Write("숫자를 입력하세요 : ");
int num2 = int.Parse(Console.ReadLine());
if (num2 % 2 == 0)
{
    Console.WriteLine($"{num2}은 짝수입니다.");
}
else
{
    Console.WriteLine($"{num2}은 홀수입니다.");
}

//0530_3_3 35
Console.Write("점수를 입력하세요 : ");
int grade = int.Parse(Console.ReadLine());
if (grade >= 90)
{
    Console.WriteLine("A등급 입니다.");
}
else if (grade >= 80)
{
    Console.WriteLine("B등급 입니다.");
}
else if (grade >= 70)
{
    Console.WriteLine("C등급 입니다.");
}
else if (grade >= 60)
{
    Console.WriteLine("D등급 입니다.");
}
else
{
    Console.WriteLine("F등급 입니다.");
}

//0530_3_4 36
Console.Write("월을 입력하세요 : ");
int month = int.Parse(Console.ReadLine());
if (month == 3 || month == 4 || month == 5)
{
    Console.WriteLine($"{month}월은 봄입니다.");
}
else if (month == 6 || month == 7 || month == 8)
{
    Console.WriteLine($"{month}월은 여름입니다.");
}
else if (month == 9 || month == 10 || month == 11)
{
    Console.WriteLine($"{month}월은 가을입니다.");
}
else
{
    Console.WriteLine($"{month}월은 겨울입니다.");
}

//0530_3_5 37
Console.Write("나이를 입력하세요 : ");
int age = int.Parse(Console.ReadLine());
Console.Write("연소득을 입력하세요(만원) : ");
int earning = int.Parse(Console.ReadLine());
if (age >= 65)
{
    Console.WriteLine($"세금 : {earning * 0.05f}만원");
}
else if (earning >= 5000)
{
    Console.WriteLine($"세금 : {earning * 0.2f}만원");
}
else if (earning >= 3000)
{
    Console.WriteLine($"세금 : {earning * 0.15f}만원");
}
else
{
    Console.WriteLine($"세금 : {earning * 0.1f}만원");
}

//0530_3_6 38
Console.Write("메뉴를 선택하세요 (1-4) : ");
int menuNum = int.Parse(Console.ReadLine());
string menu;
int menuPrice = 0;
switch (menuNum)
{
    case 1:
        menu = "햄버거";
        menuPrice = 5000;
        break;
    case 2:
        menu = "피자";
        menuPrice = 15000;
        break;
    case 3:
        menu = "치킨";
        menuPrice = 18000;
        break;
    case 4:
        menu = "파스타";
        menuPrice = 12000;
        break;
    default:
        menu = "잘못된 선택";
        break;
}
Console.WriteLine($"선택한 메뉴: {menu} ({menuPrice}원)");

//0530_3_7 39
Console.Write("첫 번째 숫자 : ");
int first = int.Parse(Console.ReadLine());
Console.Write("두 번째 숫자 : ");
int second = int.Parse(Console.ReadLine());
Console.Write("연산자 (+, -, *, /, %): ");
char oper = char.Parse(Console.ReadLine());
Console.Write("결과 : ");
switch (oper)
{
    case '+':
        Console.WriteLine($"{first} + {second} = {first + second}");
        break;
    case '-':
        Console.WriteLine($"{first} - {second} = {first - second}");
        break;
    case '*':
        Console.WriteLine($"{first} * {second} = {first * second}");
        break;
    case '/':
        Console.WriteLine($"{first} / {second} = {first / second}");
        break;
    case '%':
        Console.WriteLine($"{first} % {second} = {first % second}");
        break;
    default:
        break;
}

//0530_3_8 40
Console.Write("중간고사 점수 : ");
int mid = int.Parse(Console.ReadLine());
Console.Write("기말고사 점수 : ");
int final = int.Parse(Console.ReadLine());
Console.Write("과제 점수 : ");
int work = int.Parse(Console.ReadLine());
float total = mid * 0.4f + final * 0.4f + work * 0.2f;
Console.WriteLine($"총점 : {total:F2}점");
if (mid < 50 || final < 50)
{
    Console.WriteLine("학점 : F");
}
else if (total >= 90)
{
    Console.WriteLine("학점 : A");
}
else if (total >= 80)
{
    Console.WriteLine("학점 : B");
}
else if (total >= 70)
{
    Console.WriteLine("학점 : C");
}
else if (total >= 60)
{
    Console.WriteLine("학점 : D");
}
else
{
    Console.WriteLine("학점 : F");
}