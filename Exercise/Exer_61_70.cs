//0604_1_7 61
int[] arr = { 1, 2, 3, 4, 5 };
Console.Write("전체 초기화:");
foreach (int num in arr)
{
    Console.Write($"{num} ");
}
Console.WriteLine();
int[] arr1 = new int[5];
for (int i = 0; i < 3; i++)
{
    arr1[i] = i + 1;
}
Console.Write("부분 초기화:");
foreach (int num in arr1)
{
    Console.Write($"{num} ");
}
Console.WriteLine();
Console.Write("0으로 초기화:");
int[] arr2 = new int[5];
foreach (int num in arr2)
{
    Console.Write($"{num} ");
}

//0604_1_8 62
int[] arr3 = { 31, 28, 31, 30, 30, 30, 31, 31, 30, 31, 30, 31 };
Console.Write("월을 입력하세요 (1-12) : ");
int month = int.Parse(Console.ReadLine());
Console.WriteLine($"{month}월은 {arr3[month - 1]}일입니다.");

//0604_1_9 63
Console.Write("7번의 게임 점수를 입력하세요: ");
string[] strarr = Console.ReadLine().Split(' ');
int[] arr4 = new int[7];
for (int i = 0; i < strarr.Length; i++)
{
    arr4[i] = int.Parse(strarr[i]);
}
Console.WriteLine("=== 게임 점수 기록 ===");
for (int i = 0; i < arr4.Length; i++)
{
    Console.WriteLine($"게임 {i + 1} : {arr4[i]}점");
}

//0604_1_10 64
int[] arr5 = { 10, 20, 30, 40, 50 };
Console.WriteLine("정상 범위 내 접근: ");
for (int i = 0; i < arr5.Length; i++)
{
    Console.WriteLine($"arr[{i}] = {arr5[i]}");
}

//0604_2_1 65
Console.Write("10개의 정수를 입력하세요: ");
string[] strarr2 = Console.ReadLine().Split(' ');
int[] arr6 = new int[10];
for (int i = 0; i < strarr2.Length; i++)
{
    arr6[i] = int.Parse(strarr2[i]);
}
int max = int.MinValue, min = int.MaxValue;
foreach (int num in arr6)
{
    if (num > max)
    {
        max = num;
    }
    if (num < min)
    {
        min = num;
    }
}
Console.WriteLine($"최대값 : {max}");
Console.WriteLine($"최소값 : {min}");

//0604_2_2 66
int[] arr7 = { 10, 25, 30, 45, 50, 65, 70, 85, 90, 100 };
Console.Write("배열: ");
foreach (int num in arr7)
{
    Console.Write($"{num} ");
}
Console.Write("\n찾을 값을 입력하세요: ");
int tmpnum = int.Parse(Console.ReadLine());
for (int i = 0; i < arr7.Length; i++)
{
    if (arr7[i] == tmpnum)
    {
        Console.Write($"{tmpnum}는 배열의 {i + 1}번째 위치(인덱스 {i})에 있습니다.");
    }
}

//0604_2_3 67
int[] arr8 = { 10, 20, 30, 40, 50 };
Console.Write("원본 배열: ");
foreach (int num in arr8)
{
    Console.Write($"{num} ");
}
Console.Write("\n교환할 인덱스 두 개를 입력하세요: ");
string[] strarr3 = Console.ReadLine().Split(' ');
int[] swap = new int[2];
for (int i = 0; i < strarr3.Length; i++)
{
    swap[i] = int.Parse(strarr3[i]);
}
int tmp = arr8[swap[0]];
arr8[swap[0]] = arr8[swap[1]];
arr8[swap[1]] = tmp;
Console.Write("교환 후 배열: ");
for (int i = 0; i < arr8.Length; i++)
{
    Console.Write($"{arr8[i]} ");
}

//0604_2_4 68
Console.Write("\n10개의 정수를 입력하세요: ");
string[] strarr4 = Console.ReadLine().Split(' ');
int[] arr9 = new int[10];
for (int i = 0; i < strarr4.Length; i++)
{
    arr9[i] = int.Parse(strarr4[i]);
}
int even = 0, odd = 0;
foreach (int num in arr9)
{
    if (num % 2 == 0)
    {
        even++;
    }
    else
    {
        odd++;
    }
}
Console.WriteLine($"짝수 개수: {even}개");
Console.WriteLine($"홀수 개수: {odd}개");

//0604_2_5 69
Console.Write("5개의 정수를 입력하세요: ");
string[] strarr5 = Console.ReadLine().Split(' ');
int[] arr10 = new int[5];
for (int i = 0; i < strarr5.Length; i++)
{
    arr10[i] = int.Parse(strarr5[i]);
}
Console.Write("정렬 전: ");
foreach (int num in arr10)
{
    Console.Write($"{num} ");
}

for (int i = 0; i < arr10.Length - 1; i++)
{
    for (int j = 0; j < arr10.Length - 1 - i; j++)
    {
        if (arr10[j] > arr10[j + 1])
        {
            int temp = arr10[j];
            arr10[j] = arr10[j + 1];
            arr10[j + 1] = temp;
        }
    }
}
Console.Write("\n정렬 후: ");
foreach (int num in arr10)
{
    Console.Write($"{num} ");
}

//0604_2_6 70
Console.Write("\n10개의 정수를 입력하세요: ");
string[] strarr6 = Console.ReadLine().Split(' ');
int[] arr11 = new int[10], del = new int[10], exist = new int[10];
for (int i = 0; i < strarr6.Length; i++)
{
    arr11[i] = int.Parse(strarr6[i]);
}

int delCount = 0, existCount = 0;
for (int i = 0; i < arr11.Length; i++)
{
    int count = 0;
    bool isSame = false;
    for (int j = 0; j < i; j++)
    {
        if (arr11[i] == arr11[j])
        {
            count++;
            isSame = true;
        }
    }
    if(isSame && count == 1)
    {
        del[delCount++] = arr11[i];
    }
    else if(!isSame)
    {
        exist[existCount++] = arr11[i];
    }
}
Console.Write("\n중복된 값 : ");
for(int i = 0; i < delCount; i++)
{
    Console.Write($"{del[i]} ");
}
Console.Write("\n중복 제거 후 : ");
for(int i = 0; i < existCount; i++)
{
    Console.Write($"{exist[i]} ");
}