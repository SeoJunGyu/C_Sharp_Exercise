//0602_9 51
Console.WriteLine("=== 구구단 ===");
for (int i = 1; i <= 9; i++)
{
    for (int j = 2; j <= 5; j++)
    {
        Console.Write($"{j} * {i} = {j * i,-4}");
    }
    Console.WriteLine();
}
Console.WriteLine("");
for (int i = 1; i <= 9; i++)
{
    for (int j = 6; j <= 9; j++)
    {
        Console.Write($"{j} * {i} = {j * i,-4}");
    }
    Console.WriteLine();
}

//0602_10 52
Console.Write("자연수를 입력하세요:");
int num = int.Parse(Console.ReadLine());
Console.WriteLine($"2부터 {num}까지의 소수: ");
int count = 0;
for (int i = 2; i <= num; i++)
{
    bool isPrime = true;
    for (int j = 2; j < i; j++)
    {
        if (i % j == 0)
        {
            isPrime = false;
        }
    }
    if (isPrime)
    {
        count++;
        Console.Write($"{i} ");
    }
}
Console.WriteLine($"\n총 {count}개의 소수가 있습니다.");

//0602_2_1 53
Console.WriteLine("=== 은행 계좌 관리 시스템 ===");
Console.WriteLine("계좌 개설을 위해 정보를 입력하세요.");
string name;
int age = 0, price = 0;
while (true)
{
    Console.Write("고객 이름 : ");
    name = Console.ReadLine();
    Console.Write("나이 : ");
    age = int.Parse(Console.ReadLine());
    Console.Write("초기 입금액 : ");
    price = int.Parse(Console.ReadLine());

    if (price > 0 || price == 0)
    {
        Console.WriteLine("\n계좌가 성공적으로 개설되었습니다!");
        break;
    }
    Console.WriteLine("초기 금액이 0보다 낮습니다.");
    Console.Clear(); // 화면 클리어
    System.Threading.Thread.Sleep(1500); // 대기
}
Console.WriteLine($"고객명 : {name} ({age}세)");
Console.WriteLine($"초기 잔액 : {price:N0}원");
float adddiscount = age >= 65 ? 0.5f : (age < 30 ? 0.2f : 0.0f);
float discount = 3.0f + adddiscount;
Console.WriteLine($"적용 이율 : {discount}% (우대 {adddiscount}% 포함)");
Console.WriteLine();

int tradecount = 0;
while (true)
{
    Console.WriteLine("\n=== 메뉴 ===");
    Console.WriteLine("1. 입금");
    Console.WriteLine("2. 출금");
    Console.WriteLine("3. 잔액 조회");
    Console.WriteLine("4. 이자 계산");
    Console.WriteLine("5. 계좌 정보");
    Console.WriteLine("0. 종료");
    Console.Write("선택 : ");
    int choice = int.Parse(Console.ReadLine());

    switch (choice)
    {
        case 1:
            Console.Write("입금할 금액 : ");
            int input = int.Parse(Console.ReadLine());
            if (input < 0)
            {
                Console.WriteLine("음수 금액입니다.");
                break;
            }
            price += input;
            Console.WriteLine("입금이 완료되었습니다.");
            Console.WriteLine($"현재 잔액 : {price}원");
            Console.WriteLine($"거래 횟수 : {++tradecount}회 ({(tradecount > 5 ? "500원 수수료" : "무료")})");
            break;
        case 2:
            Console.Write("출금할 금액 : ");
            int output = int.Parse(Console.ReadLine());
            if (output < 0)
            {
                Console.WriteLine("음수 금액입니다.");
                break;
            }
            else if (output > price)
            {
                Console.WriteLine("잔액 부족");
                break;
            }
            else if (tradecount >= 5 && output + 500 > price)
            {
                Console.WriteLine("잔액 부족");
                break;
            }
            price -= output;
            Console.WriteLine("출금이 완료되었습니다.");
            if (tradecount >= 5)
            {
                price -= 500;
            }
            Console.WriteLine($"현재 잔액 : {price}원");
            Console.WriteLine($"거래 횟수 : {++tradecount}회 ({(tradecount > 5 ? "500원 수수료" : "무료")})");
            break;
        case 3:
            Console.WriteLine($"현재 잔액 : {price}원");
            break;
        case 4:
            Console.WriteLine($"이자 : {price * discount / 100})");
            break;
        case 5:
            Console.WriteLine($"고객명 : {name} ({age}세)");
            Console.WriteLine($"초기 잔액 : {price:N0}원");
            Console.WriteLine($"적용 이율 : {discount}% (우대 {adddiscount}% 포함)");
            break;
        case 0:
            Console.WriteLine("계좌 관리 종료");
            break;
    }
    if (choice == 0)
    {
        break;
    }
}

//0602_2_2 54
int reset = 1;
while (true)
{
    Console.WriteLine("\n=== 수학 연산 및 단위 변환 계산기 ===");
    Console.WriteLine("1. 기본 사칙연산");
    Console.WriteLine("2. 원의 넓이/둘레 계산");
    Console.WriteLine("3. 온도 변환");
    Console.WriteLine("4. 단위 변환");
    Console.WriteLine("5. 복리 이자 계산");
    Console.WriteLine("0. 종료");
    Console.Write("선택 : ");
    int choice2 = int.Parse(Console.ReadLine());
    switch (choice2)
    {
        case 1:
            Console.WriteLine("=== 기본 사칙연산 ===");
            Console.Write("첫번째 숫자를 입력하세요 : ");
            int first = int.Parse(Console.ReadLine());
            Console.Write("두번째 숫자를 입력하세요 : ");
            int second = int.Parse(Console.ReadLine());
            Console.Write("연산자를 입력하세요 (+, -, *, /) : ");
            char oper = char.Parse(Console.ReadLine());
            if (oper == '/' && second == 0)
            {
                Console.WriteLine("0으로 나누기 방지");
                break;
            }
            int result = 0;
            if (oper == '+')
            {
                result = first + second;
            }
            if (oper == '-')
            {
                result = first - second;
            }
            if (oper == '*')
            {
                result = first * second;
            }
            if (oper == '/')
            {
                result = first / second;
            }
            Console.WriteLine($"결과 : {first} {oper} {second} = {result}");
            break;
        case 2:
            Console.WriteLine("=== 원의 넓이/둘레 계산 ===");
            Console.Write("반지름을 입력하세요 : ");
            int radius = int.Parse(Console.ReadLine());
            Console.WriteLine("\n=== 계산 결과 ===");
            Console.WriteLine($"반지름 : {radius:F2}");
            Console.WriteLine($"둘레 : {radius * 2.0f * float.Pi:F2}");
            Console.WriteLine($"넓이 : {radius * radius * float.Pi:F2}");
            break;
        case 3:
            Console.WriteLine("\n=== 온도 변환 ===");
            Console.WriteLine("1.섭씨 -> 화씨");
            Console.WriteLine("2.화씨 -> 섭씨");
            Console.Write("변환 방향을 선택하세요:");
            int temnum = int.Parse(Console.ReadLine());
            switch (temnum)
            {
                case 1:
                    Console.Write("\n섭씨 온도를 입력하세요: ");
                    float c = float.Parse(Console.ReadLine());
                    Console.WriteLine("\n=== 계산 결과 ===");
                    Console.WriteLine($"섭씨: {c:F2}`C");
                    Console.WriteLine($"화씨: {c * 9 / 5 + 32:F2}`F");
                    break;
                case 2:
                    Console.Write("\n화씨 온도를 입력하세요: ");
                    float f = float.Parse(Console.ReadLine());
                    Console.WriteLine("\n=== 계산 결과 ===");
                    Console.WriteLine($"섭씨: {(f - 32) * 5 / 9:F2}`C");
                    Console.WriteLine($"화씨: {f:F2}`F");
                    break;
            }
            break;
        case 4:
            Console.WriteLine("\n=== 단위 변환 ===");
            Console.WriteLine("1. 길이 변환 (미터 <-> 피트)");
            Console.WriteLine("2. 무게 변환 (킬로그램 <-> 파운드)");
            Console.Write("변환 방향을 선택하세요:");
            int unitnum = int.Parse(Console.ReadLine());
            switch (unitnum)
            {
                case 1:
                    Console.WriteLine("\n=== 길이 변환 ===");
                    Console.WriteLine("1. 미터 -> 피트");
                    Console.WriteLine("2. 피트 -> 미터");
                    Console.Write("변환 방향을 선택하세요:");
                    int lengthnum = int.Parse(Console.ReadLine());
                    switch (lengthnum)
                    {
                        case 1:
                            Console.Write("\n미터를 입력하세요: ");
                            float meter = float.Parse(Console.ReadLine());
                            Console.WriteLine("\n=== 계산 결과 ===");
                            Console.WriteLine($"미터: {meter:F2}m");
                            Console.WriteLine($"피트: {meter * 3.28084f:F2}ft");
                            break;
                        case 2:
                            Console.Write("\n피트를 입력하세요: ");
                            float pit = float.Parse(Console.ReadLine());
                            Console.WriteLine("\n=== 계산 결과 ===");
                            Console.WriteLine($"미터: {pit / 3.28084f:F2}m");
                            Console.WriteLine($"피트: {pit:F2}ft");
                            break;
                    }
                    break;
                case 2:
                    Console.WriteLine("\n=== 무게 변환 ===");
                    Console.WriteLine("1. 킬로그램 -> 파운드");
                    Console.WriteLine("2. 파운드 -> 킬로그램");
                    Console.Write("변환 방향을 선택하세요:");
                    int weightnum = int.Parse(Console.ReadLine());
                    switch (weightnum)
                    {
                        case 1:
                            Console.Write("\n킬로그램을 입력하세요: ");
                            float kg = float.Parse(Console.ReadLine());
                            Console.WriteLine("\n=== 계산 결과 ===");
                            Console.WriteLine($"킬로그램: {kg:F2}kg");
                            Console.WriteLine($"파운드: {kg * 2.20462f:F2}Ib");
                            break;
                        case 2:
                            Console.Write("\n파운드를 입력하세요: ");
                            float pound = float.Parse(Console.ReadLine());
                            Console.WriteLine("\n=== 계산 결과 ===");
                            Console.WriteLine($"킬로그램: {pound / 2.20462f:F2}kg");
                            Console.WriteLine($"파운드: {pound:F2}Ib");
                            break;
                    }
                    break;
            }
            break;
        case 5:
            Console.WriteLine("\n=== 복리 이자 계산 ===");
            Console.Write("원금: ");
            int price2 = int.Parse(Console.ReadLine());
            Console.Write("이율: ");
            float rate = float.Parse(Console.ReadLine());
            Console.Write("기간: ");
            int year = int.Parse(Console.ReadLine());
            float ratemoney = 0.0f;
            for (int i = 0; i < year; i++)
            {
                ratemoney += price2 * (1 + rate / 100);
            }
            Console.WriteLine($"복리 : {ratemoney}");
            break;
        case 0:
            Console.WriteLine("계산기 종료");
            break;
    }

    while (true)
    {
        Console.Write("\n계속 계산하시겠습니까? (1: 예, 0: 아니오) : ");
        reset = int.Parse(Console.ReadLine());
        if (reset != 0 && reset != 1)
        {
            continue;
        }
        else
        {
            break;
        }
    }
    if (reset == 0)
    {
        break;
    }
}

//0604_1_1 55
int[] arr = { 1, 2, 3, 4, 5 };
Console.Write("배열의 요소들 : ");
foreach (int i in arr)
{
    Console.Write($"{i} ");
}
Console.WriteLine();

//0604_1_2 56
Console.Write("10개의 정수를 입력하세요 : ");
string[] strarr = Console.ReadLine().Split(' ');
int[] arr2 = new int[10];
int sum = 0;
for (int i = 0; i < strarr.Length; i++)
{
    arr2[i] = int.Parse(strarr[i]);
}
foreach (int num1 in arr2)
{
    sum += num1;
}
Console.WriteLine($"배열 요소의 합 : {sum}");

//0604_1_3 57
Console.Write("5개의 정수를 입력하세요 : ");
string[] strarr2 = Console.ReadLine().Split(' ');
int[] arr3 = new int[5];
for (int i = 0; i < strarr2.Length; i++)
{
    arr3[i] = int.Parse(strarr2[i]);
}
Console.Write("역순 출력 : ");
for (int i = arr3.Length - 1; i >= 0; i--)
{
    Console.Write($"{arr3[i]} ");
}
Console.WriteLine();

//0604_1_4 58
Console.Write("5명의 점수를 입력하세요: ");
string[] strarr3 = Console.ReadLine().Split(' ');
float[] arr4 = new float[5];
float sum2 = 0.0f;
for (int i = 0; i < strarr3.Length; i++)
{
    arr4[i] = float.Parse(strarr3[i]);
}
Console.Write("평균 점수 : ");
foreach (int num2 in arr4)
{
    sum2 += num2;
}
Console.WriteLine($"{sum2 / 5:F2}점");

//0604_1_5 59
int[] arr5 = new int[10];
Console.WriteLine($"int 배열의 전체 크기 : {sizeof(int) * arr5.Length}바이트");
Console.WriteLine($"배열 요소의 크기 : {sizeof(int)}바이트");
Console.WriteLine($"배열 요소의 개수 : {arr5.Length}개");

//0604_1_6 60
int[] arr6 = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
Console.Write("전체 배열 : ");
foreach(int num3 in arr6)
{
    Console.Write($"{num3} ");
}
Console.Write("\n짝수 인덱스 요소 : ");
for (int i = 0; i < arr6.Length; i++)
{
    if (arr6[i] % 2 == 0)
    {
        Console.Write($"{i} ");
    }
}