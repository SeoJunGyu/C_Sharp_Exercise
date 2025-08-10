//0530_3_9 41
Console.Write("연도를 입력하세요 : ");
int year = int.Parse(Console.ReadLine());
if ((year % 4 == 0 && year % 100 != 0) || year % 400 == 0)
{
    Console.WriteLine($"{year}년은 윤년입니다.");
}

//0530_3_10 42
Console.Write("회원 등급을 입력하세요 (VIP/Gold/Silver/Normal) : ");
string rank = Console.ReadLine();
Console.Write("구매 금액을 입력하세요 : ");
int price = int.Parse(Console.ReadLine());
int baseDiscount = 5;
if (rank == "VIP")
{
    baseDiscount = 20;
}
else if (rank == "Gold")
{
    baseDiscount = 15;
}
else if (rank == "Silver")
{
    baseDiscount = 10;
}
Console.WriteLine($"기본 할인율 : {baseDiscount}%");
int addDiscount = 0;
if (price >= 1000000)
{
    addDiscount = 5;
    Console.WriteLine("추가 할인율 : 5%");
}
int totalDiscount = baseDiscount + addDiscount;
Console.WriteLine($"총 할인율 : {totalDiscount}%");
Console.WriteLine($"할인 금액 : {price * totalDiscount / 100}원");
Console.WriteLine($"최종 결제 금액 : {price * (1 - totalDiscount / 100.0f)}원");

//0602_1 43
Console.Write("자연수를 입력하세요 : ");
int num = int.Parse(Console.ReadLine());
int sum = 0;
int count = 1;
while (count <= num)
{
    sum += count;
    count++;
}
Console.WriteLine($"1부터 {num}까지의 합 : {sum}");

//0602_2 44
do
{
    Console.WriteLine("=== 게임 메뉴 ===");
    Console.WriteLine("1. 게임 시작");
    Console.WriteLine("2. 설정");
    Console.WriteLine("3. 도움말");
    Console.WriteLine("0. 종료");
    Console.Write("선택 : ");
    int num2 = int.Parse(Console.ReadLine());
    switch (num2)
    {
        case 1:
            Console.WriteLine("게임을 시작합니다!");
            break;
        case 2:
            Console.WriteLine("설정");
            break;
        case 3:
            Console.WriteLine("도움말");
            break;
        case 0:
            Console.WriteLine("게임을 종료합니다.");
            break;
    }
    if (num2 == 0)
    {
        break;
    }
}
while (true);

//0602_3 45
Console.Write("단수를 입력하세요: ");
int num3 = int.Parse(Console.ReadLine());
for (int i = 1; i < 10; i++)
{
    Console.WriteLine($"{num3} X {i} = {num3 * i}");
}

//0602_4 46
Console.Write("자연수를 입력하세요: ");
int num4 = int.Parse(Console.ReadLine());
int total = 1;
for (int i = 1; i <= num4; i++)
{
    total *= i;
}
Console.WriteLine($"{num4}! = {total}");

//0602_5 47
Console.Write("줄 수를 입력하세요: ");
int num5 = int.Parse(Console.ReadLine());
for (int i = 0; i < num5; i++)
{
    for (int j = 0; j <= i; j++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}

//0602_6 48
Console.Write("줄 수를 입력하세요: ");
int num6 = int.Parse(Console.ReadLine());
for (int i = 0; i < num6; i++)
{
    for (int j = 0; j < num6 - i; j++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}

//0602_7 49
int sol = 42;
Console.WriteLine("1부터 100 사이의 숫자를 맞춰보세요!");
while (true)
{
    Console.Write("숫자를 입력하세요 : ");
    int num7 = int.Parse(Console.ReadLine());
    if (num7 > sol)
    {
        Console.WriteLine("틀렸습니다! 더 작은 수 입니다");
    }
    else if (num7 < sol)
    {
        Console.WriteLine("틀렸습니다! 더 큰 수 입니다");
    }
    else
    {
        Console.WriteLine("정답입니다! 축하합니다!");
        break;
    }
}

//0602_8 50
Console.WriteLine("3의 배수를 제외한 1부터 20까지의 수");
for(int i = 1; i <= 20; i++)
{
    if(i % 3 == 0)
    {
        continue;
    }
    Console.Write($"{i} ");
}