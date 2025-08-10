using System.Collections.Generic;
using static System.Net.Mime.MediaTypeNames;

Main([]);
static void Main(string[] args)
{
    //0605_3 81
    string str = "GameProgramming";
    char[] str2 = new char[str.Length];
    for (int i = 0; i < str.Length; i++)
    {
        str2[i] = str[i];
    }
    Console.Write("원본 문자열: ");
    for (int i = 0; i < str.Length; i++)
    {
        Console.Write($"{str[i]}");
    }
    Console.Write("\n복사된 문자열: ");
    for (int i = 0; i < str.Length; i++)
    {
        Console.Write($"{str2[i]}");
    }
    Console.WriteLine("\n복사성공");

    //0605_4 82
    Console.Write("문자열을 입력하세요: ");
    string str3 = Console.ReadLine();
    char[] reverse = new char[str3.Length];
    bool isSame = true;
    for (int i = 0; i < str3.Length; i++)
    {
        reverse[i] = str3[str3.Length - i - 1];
        if (reverse[i] != str3[i])
        {
            isSame = false;
        }
    }
    string str4 = new string(reverse);
    Console.WriteLine($"뒤집은 문자열: {str4}");
    if (isSame)
    {
        Console.WriteLine("회문입니다!");
    }
    else
    {
        Console.WriteLine("회문아님");
    }

    //0609_3_1 83
    printGameMessage();

    //0609_3_2 84
    Console.Write("플레이어 이름을 입력하세요: ");
    string name = Console.ReadLine();
    welcomePlayer(name);

    //0609_3_3 85
    Console.Write("첫 번째 수: ");
    int first = int.Parse(Console.ReadLine());
    Console.Write("두 번째 수: ");
    int second = int.Parse(Console.ReadLine());
    Console.Write($"두 수의 합: {addNumbers(first, second)}");

    //0609_3_4 86
    int basenum = 100, bonus = 50;
    Console.WriteLine($"기본 점수: {basenum}");
    Console.WriteLine($"보너스 점수: {bonus}");
    Console.WriteLine($"두 수의 합: {calculateScore(basenum, bonus)}");

    //0609_3_5 87
    int health = 100;
    takeDamage(ref health, 10);
    takeDamage(ref health, 15);
    takeDamage(ref health, 10);

    //0609_3_6 88
    Console.Write("현재 경험치를 입력하세요:");
    int exp = int.Parse(Console.ReadLine());
    calculateLevel(exp);

    //0609_3_7 89
    calculateItemPrice(5, 1200);

    //0609_3_8 90
    convertTime(125);

    //0609_3_9 91
    healPlayer(80, 100, 30);

    //0609_3_10 92
    Console.WriteLine("=== 캐릭터 정보 ===");
    printPlayerName("DragonSlayer");
    printPlayerLevel(15);
    printPlayerHP(250);
}

static void printGameMessage()
{
    Console.WriteLine("Hello, Game World!");
}

static void welcomePlayer(string playerName)
{
    Console.WriteLine($"환영합니다, {playerName}님!");
}

static int addNumbers(int a, int b) => a + b;
static int calculateScore(int baseScore, int bonusScore) => baseScore + bonusScore;
static void takeDamage(ref int currentHP, int damage)
{
    currentHP -= damage;
    Console.WriteLine($"데미지를 받았습니다! 현재 HP: {currentHP}");
}
static void calculateLevel(int exp)
{
    int level = exp / 100;
    int nextExp = exp % 100;

    Console.WriteLine($"현재 레벨: {level}");
    Console.WriteLine($"다음 레벨까지 필요한 경험치: {100 - nextExp}");
}

static void calculateItemPrice(int quantity, int unitPrice)
{
    Console.WriteLine($"아이템 개수: {quantity}");
    Console.WriteLine($"단가: {unitPrice}원");
    Console.WriteLine($"총 가격: {quantity * unitPrice}원");
}

static void convertTime(int seconds)
{
    int minute = seconds / 60, second = seconds % 60;

    Console.WriteLine($"총 시간(초): {seconds}");
    Console.WriteLine($"변환된 시간: {minute}분 {second}초");
}

static void healPlayer(int currentHP, int maxHP, int healAmount)
{
    int heal = currentHP + healAmount;
    Console.WriteLine($"최대 체력: {maxHP}");
    Console.WriteLine($"회복량: {healAmount}");
    if(heal > maxHP)
    {
        currentHP = maxHP;
        Console.Write($"회복 후 체력: {currentHP} (최대 체력 제한)");
    }
    else
    {
        currentHP = heal;
        Console.Write($"회복 후 체력: {currentHP}");
    }
}

static void printPlayerName(string name)
{
    Console.WriteLine($"이름: {name}");
}
static void printPlayerLevel(int level)
{
    Console.WriteLine($"레벨: {level}");
}
static void printPlayerHP(int hp)
{
    Console.WriteLine($"체력: {hp}");
}