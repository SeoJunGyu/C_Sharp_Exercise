using System.Linq.Expressions;
using System.Net.Security;

Main([]);
static void Main(string[] args)
{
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

}