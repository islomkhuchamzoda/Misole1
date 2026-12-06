/*
 //1

 var a = 15 ;
if (a > 0)
{
    a = a + 1;
}
Console.WriteLine(a);
//2

var a = 15;
if (a > 0)
{
    a = a + 1;
    a = a - 2;
}
Console.WriteLine(a);
//3

var a = 0;
if (a > 0)
{
    a = a + 1;
}
else if (a < 0)
{
    a = a - 2;
}
else
{
    a = 10;
}
Console.WriteLine(a);
//4
int a = 5;
int b = -2;
int c = 7 ;

byte f1 = 0;

if (a > 0)
    f1++;

if (b > 0)
    f1++;

if (c > 0)
    f1++;

Console.WriteLine(f1);

//5
int a = 5;
int b = -2;
int c = 7;

int f1 = 0;
int f2 = 0;

if (a > 0)
    f1++;
if (b > 0)
    f1++;
if (c > 0)
    f1++;

if (a < 0)
    f2++;
if (b < 0)
    f2++;
if (c < 0)
    f2++;

Console.WriteLine("Musbat: " + f1);
Console.WriteLine("Manfi: " + f2);

//6

var a = 15;
var b = 10;
if ( a > b )
{
    Console.WriteLine(a);
}
else
{
    Console.WriteLine(b);
}
//7


var a = 15;
var b = 10;
if ( a < b )
{
    Console.WriteLine(a);
}
else
{
    Console.WriteLine(b);
}

//8

var a = 15;
var b = 10;
if ( a < b )
{
    Console.WriteLine(a);
    Console.WriteLine(b);
}
else
{
    Console.WriteLine(a);
    Console.WriteLine(b);
}

//9

var A = 15;
var B = 10;

if (A > B)
{
    var f1 = A;
    A = B;
    B = f1;
}

Console.WriteLine(A);
Console.WriteLine(B);
//10

int A = 15;
int B = 10;

if (A != B)
{
    int f1 = A + B;
    A = f1;
    B = f1;
}
else
{
    A = 0;
    B = 0;
}

Console.WriteLine(A);
Console.WriteLine(B);

//11

var a = 5;
var b = 10;

if (a != b)
{
    int f1 = Math.Max(a, b) ;
    a = f1;
    b = f1;
}
else
{
    a = 0;
    b = 0;
}
Console.WriteLine(a);
Console.WriteLine(b);
//12

byte A = 15;
byte B = 10;
byte C = 5;

int min = A;

if (B < min)
    min = B;

if (C < min)
    min = C;

Console.WriteLine(min);
//13


byte A = 15;
byte B = 5;
byte C = 10;

int f1 = A;

if (B < f1)
    f1 = B;

else if (C < f1)
{
    f1 = C;
}


Console.WriteLine(f1);

//14

byte A = 15;
byte B = 10;
byte C = 5;

int min = A;
int max = C;

if (B < min)
    min = B;

if (C < min)
    min = C;

if (A > max)
    max = A;

if (A > max)
    max = B;
Console.WriteLine(min);
Console.WriteLine(max);
//15

int a = 15;
int b = 10;
int c = 5;

int min = Math.Min(a, Math.Min(b, c));

int f1 = a + b + c - min;

Console.WriteLine(f1);
//16

var a = 2;
var b = 2;
var c = 2;

if ( a < b && b < c )
{
    a = b * 2;
    b = c * 2;
    c = a * 2;
}
else
{
    a = a - a;
    b = b - b;
    c = c - c;
}

Console.WriteLine(a);
Console.WriteLine(b);
Console.WriteLine(c);
//17

var a = 2;
var b = 3;
var c = 4;

if (a < b && b < c || a > b && b > c)
{
    a = b * 2;
    b = c * 2;
    c = a * 2;
}
else
{
    a = a - a;
    b = b - b;
    c = c - c;
}

Console.WriteLine($"a = {a}, b = {b}, c = {c}");

//18

int A = 2;
int B = 2;
int C = 9;

if (A == B)
{
    Console.WriteLine(3);
}
else if (A == C)
{
    Console.WriteLine(2);
}
else
{
    Console.WriteLine(1);
}
//19


int A = 2;
int B = 2;
int C = 2;
int D = 2;

if (A != B && A != C  && A != D)
{
    Console.WriteLine(1);
}
else if (B != A && B != C  && B != D)
{
    Console.WriteLine(2);
}
else if (C != A && C != B && C != D)
{
    Console.WriteLine(3);
}
else
{
    Console.WriteLine(4);
}
//20

int A = 10;
int B = 15;
int C = 20;

double AB = Math.Abs(A - B);
double AC = Math.Abs(A - C);

if (AB < AC)
{
    Console.WriteLine(B);
    Console.WriteLine(AB);
}
else
{
    Console.WriteLine(C);
    Console.WriteLine(AC);
}
 //21


var x = 10;
var y = 20;

if (x == 0 && y == 0)
{
    Console.WriteLine(0);
}
else if (y == 0)
{
    Console.WriteLine(1);
}
else if (x == 0)
{
    Console.WriteLine(2);
}
else
{
    Console.WriteLine(3);
}

//22


var x = -5;
var y = 5;

if (x == 0 && y == 0)
{
    Console.WriteLine(1);
}
else if (x < 0 && y > 0)
{
    Console.WriteLine(2);
}
else if (x < 0 && y < 0)
{
    Console.WriteLine(3);
}
else if (x > 0 && y < 0)
{
    Console.WriteLine(4);
}

//23

int x1 =5;
int y1 =10;
int x2 =15;
int y2 =25;
int x3 =35;
int y3 =40;

int x4;
int y4;

if (x1 == x2)
{
    x4 = x3;
}
else if (x1 == x3)
{
    x4 = x2;
}
else
{
    x4 = x1;
}

if (y1 == y2)
{
    y4 = y3;
}
else if (y1 == y3)
{
    y4 = y2;
}
else
{
    y4 = y1;
}

Console.WriteLine(x4);
Console.WriteLine(y4);
// 24

int x = 15;
double f;

if (x > 0) 
{ 
    f = 2 * Math.Sin(x);
}
else 
{ 
    f = 6 - x;
} 
Console.WriteLine(f);        
//25

int x = 5;
int f;

if (x < -2 || x > 2)
    f = 2 * x;
else
    f = -3 * x;
Console.WriteLine(f);
//26

var x = -5;

if (x <= 0)
{
    Console.WriteLine(-x);
}
else if (x < 2)
{
    Console.WriteLine(x * x);
}
else
{
    Console.WriteLine(4);
}
//27 

double x = - 5;

int f;

if (x < 0)
{
    f = 0;
}
else
{
    int n = (int)x;
    if (n % 2 == 0)
        f = 1;
    else
        f = -1;
}

Console.WriteLine(f);
//28 

var s = 2000;
if ( s % 400 == 0 ) 
{
    Console.WriteLine(366);
}
else if (s % 4 == 0 && s % 100 != 0)
{
    Console.WriteLine(366);
}
else
{
    Console.WriteLine(365);
}
//29

var a = 12;
if (a == 0) 
{
    Console.WriteLine("sifri");
}
else if (a > 0 &&  a % 2 == 0)
{
    Console.WriteLine("juft");
}
else if (a > 0 && a % 2 != 0)
{
    Console.WriteLine("toq");
}
else if (a > 0 && a % 2 == 0)
{
    Console.WriteLine("juft");
}
else
{
    Console.WriteLine("tooq");
}

//30 

int n = 100;

if (n >= 1 && n <= 9)
{
    Console.WriteLine("yaraqma");
}
else if (n >= 10 && n <= 99)
{
    Console.WriteLine("duraqama");
}
else if (n >= 100 && n <= 999)
{
    Console.WriteLine("seraqama");
}*/
