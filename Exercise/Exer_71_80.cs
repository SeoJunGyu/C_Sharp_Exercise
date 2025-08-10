//0604_2_7 71
int[] arr = { 1, 2, 3, 4, 5 };
Console.Write("원본 배열 : ");
foreach (int num in arr)
{
    Console.Write($"{num} ");
}
Console.WriteLine();
for (int i = 1; i <= 2; i++)
{
    int tmp = arr[0];
    for (int j = 0; j < arr.Length - 1; j++)
    {
        arr[j] = arr[j + 1];
    }
    arr[arr.Length - 1] = tmp;
    Console.Write($"왼쪽으로 {i}회 회전: ");
    foreach (int num in arr)
    {
        Console.Write($"{num} ");
    }
    Console.WriteLine();
}

//0604_2_8 72
int[] inventory = new int[10];
while (true)
{
    Console.Write("현재 인벤토리 : ");
    foreach (int num in inventory)
    {
        Console.Write($"[{num}]");
    }
    Console.WriteLine();
    Console.Write("명령 입력 (A:추가, R:제거, Q:종료): ");
    string[] input = Console.ReadLine().Split(' ');
    if (char.Parse(input[0]) == 'Q')
    {
        break;
    }
    char menu = char.Parse(input[0]);
    int item = int.Parse(input[1]);
    int slot = int.Parse(input[2]);
    switch (menu)
    {
        case 'A':
            inventory[slot] = item;
            Console.WriteLine($"아이템 {item}을 {slot}번 슬롯에 추가했습니다.");
            break;
        case 'R':
            inventory[slot] = 0;
            Console.WriteLine($"아이템 {item}을 {slot}번 슬롯에서 제거했습니다.");
            break;
    }
}

//0604_2_9 73
Console.Write("5명의 점수를 입력하세요: ");
string[] strarr = Console.ReadLine().Split(' ');
int[] arr2 = new int[5], rank = new int[5];
for (int i = 0; i < strarr.Length; i++)
{
    arr2[i] = int.Parse(strarr[i]);
    rank[i] = 1;
}

for (int i = 0; i < 5; i++)
{
    for (int j = 0; j < 5; j++)
    {
        if (arr2[j] > arr2[i])
        {
            rank[i]++;
        }
    }
}
for (int i = 0; i < 5; i++)
{
    Console.WriteLine($"학생 {i + 1} : {arr2[i]}점 ({rank[i]}등)");
}

//0604_2_10 74
Console.Write("7일간의 데이터: ");
string[] strarr2 = Console.ReadLine().Split(' ');
int[] arr3 = new int[7];
for (int i = 0; i < strarr2.Length; i++)
{
    arr3[i] = int.Parse(strarr2[i]);
}
Console.WriteLine("5일간의 이동평균");
for (int i = 0; i < 3; i++)
{
    int sum = 0;
    for (int j = i; j < i + 5; j++)
    {
        sum += arr3[j];
    }
    Console.WriteLine($"{i + 1}-{i + 5}일: {(float)sum / 5:F2}");
}

//0604_3_1 75
int[,] matrix = new int[3, 3]
    {
        {1, 2, 3 },
        {4, 5, 6 },
        {7, 8, 9 }
    };
Console.WriteLine("3 x 3 행렬:");
for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 3; j++)
    {
        Console.Write($"{matrix[i, j]} ");
    }
    Console.WriteLine();
}

//0604_3_2 76
//전치행렬 : 행과 열을 교환하는 행렬
Console.WriteLine("원본 행렬:");
int[,] matrix2 = new int[3, 3]
    {
        {1, 2, 3 },
        {4, 5, 6 },
        {7, 8, 9 }
    };
for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 3; j++)
    {
        Console.Write($"{matrix2[i, j]} ");
    }
    Console.WriteLine();
}
Console.WriteLine("전치 행렬:");
for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 3; j++)
    {
        Console.Write($"{matrix2[j, i]} ");
    }
    Console.WriteLine();
}

//0604_3_3 77
int[,] matrix3 = new int[3, 4];
for (int i = 0; i < 3; i++)
{
    Console.Write($"점수 4개입력 {i + 1}: ");
    string[] strarr3 = Console.ReadLine().Split();
    for (int j = 0; j < 4; j++)
    {
        matrix3[i, j] = int.Parse(strarr3[j]);
    }
}
Console.WriteLine("\n=== 성적표 ===");
Console.WriteLine("\t  국어 영어 수학 과학 | 총점 평균");
for (int i = 0; i < 3; i++)
{
    Console.Write($"학생 {i + 1}: ");
    int sum = 0;
    for (int j = 0; j < 4; j++)
    {
        sum += matrix3[i, j];
        Console.Write($"{matrix3[i, j],5}");
    }
    Console.Write($"  | {sum} {sum / 4.0f:F2}\n");
}

//0604_3_4 78
int[,] map = new int[5, 5]
    {
        {1,1,1,1,1 },
        {1,0,0,0,1 },
        {1,0,2,0,1 },
        {1,0,0,3,1 },
        {1,1,1,1,1 }
    };
Console.WriteLine("\n게임 맵:");
for (int i = 0; i < 5; i++)
{
    for (int j = 0; j < 5; j++)
    {
        switch (map[i, j])
        {
            case 0:
                Console.Write(". ");
                break;
            case 1:
                Console.Write("# ");
                break;
            case 2:
                Console.Write("P ");
                break;
            case 3:
                Console.Write("G ");
                break;
        }
    }
    Console.WriteLine();
}

//0605_1 79
Console.Write("이름을 입력하세요: ");
string name = Console.ReadLine();
Console.WriteLine($"안녕하세요, {name}님!");

//0605_2 80
Console.Write("문자열을 입력하세요: ");
string str = Console.ReadLine();
Console.WriteLine($"문자열 길이: {str.Length}자");