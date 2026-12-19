//1
/*int A = -5;
if (A > 0) A++;
{
    Console.WriteLine(A);
}
//2
int B = -4;
if (B > 0) B++;
else B-= 2 ;
{
    Console.WriteLine(B);
}
//3
int A = 0;
if (A > 0) A++;
else if (A < 0) A -= 2;
else A = 10;
Console.WriteLine(A);
//4
int a = -2;
int b = 2;
int c = 2;
int n = 0;
if (a>0) n++;
if (b>0) n++;
if (c>0) n++;
Console.WriteLine(n);
//5
int a = -2;
int b = 2;
int c = 2;
int p = 0;
int m = 0;
if (a > 0) p++;
if (a < 0) p++;  
if (b > 0) m++;
if (b < 0) m++;
if (c > 0) p++;
if (c < 0) p++;
Console.WriteLine(p+" , "+m );
//6
int a = 5;
int b = 6;
if (a > b)Console.WriteLine(a);
else Console.WriteLine(b);
//7

int a = 10;
int b = 5;
if (a<b) Console.WriteLine(a);
else
{
    Console.WriteLine(b);   
}
//8 

int A = 10;
int B = 25;
if (A < B) 
{
    Console.WriteLine(B);
    Console.WriteLine(A);
}

//9

int A = 15;
int B = 5;
if (A>B)
{
int f1 = A;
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
int a = 10, b = 5;

if (a != 0)
    a = b = Math.Max(a, b);
else
    a = b = 0;

Console.WriteLine(a);
Console.WriteLine(b);

//12
int A = 25, B = 20 ,C = 10;

if(A<B) 
    Console.WriteLine(A);
else if(B<C) 
    Console.WriteLine(B);
else
    Console.WriteLine(C);
//13 
 
int a = 25;
int b = 10;
int c = 20;
int f1 = a;
if (b < f1 )
    f1=b;
else if (b < f1)
{
    f1 = c;
}
Console.WriteLine(f1);

//14

int A = 10, B = 20, C = 30;

int min=A,max=C;

if(B<min)
    min=B;
if(C<min) 
    min=C;
if(A>max)
    max=A;
if(B>max)
    max=B;

Console.WriteLine(min);
Console.WriteLine(max);

//15
int a = 15, b = 10, c = 5;

Console.WriteLine(a + b + c - Math.Min(a, Math.Min(b, c)));

//16

int a = 2, b = 3, c = 2;
if (a < b)
{
    a *= 2;
    b *= 2;
    c *= 2;
}
else a = b = c = 0;

Console.WriteLine(a);
Console.WriteLine(b);
Console.WriteLine(c);

//17
int A = 2; 
int B = 3;
int C = 6;
if (A < B && B < C || A > B && B > C)
{
    A *= 2;
    B *= 2;
    C *= 2;
}
else A = B = C = 0;

Console.WriteLine(A);
Console.WriteLine(B);
Console.WriteLine(C);
//18 

int a = 5, b = 2, c = 5;

if (a == b)
    Console.WriteLine(3);
else if (a == c)
    Console.WriteLine(2);
else
    Console.WriteLine(1);
//19

int A = 1, B = 2, C = 2, D = 2;

if (A != B && A != C && A != D)
    Console.WriteLine(1);

else if (B != A && B != C && B != D)
    Console.WriteLine(2);

else if (C != A && C != B && C != D)
    Console.WriteLine(3);

else
    Console.WriteLine(4);
//20
int A = 10, B = 20, C = 12;
double AB = Math.Abs(A - B), AC = Math.Abs(A - C);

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

int  x = 0, y = 10;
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

int X = 10;
int Y = 5;
if (X == 0 && Y == 0 )
{
    Console.WriteLine(1);
}

if (X < 0 && Y  > 0)
{
    Console.WriteLine(2);
}
else if (X < 0 && Y < 0)
{
    Console.WriteLine(3);
}
else if (X > 0 && Y > 0)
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
//24

int x = -10; 
int f;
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
int X = 5; 
int f;
if (X < -2 || X > 0)
    f = 2 * X;
else
    f = -3 * X;
Console.WriteLine(f);
//26

int x = 10;

if (x <= 0)
{
    Console.WriteLine(-x);
}
else if ( x < 2 )
{
    Console.WriteLine(Math.Pow(x, 2));
}
else
{
    Console.WriteLine(4);
}
//27 

int x = 10;
int f;
if (x < 0 )
{
    f = 0;
}
else
{
    int n =  x;
    if (n % 2 == 0)
        f = 1;
    else
        f = -1;
}

Console.WriteLine(f);

//28

var s = 1200;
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

var a = 11;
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
    Console.WriteLine("toq");
}

//30

int A = 21;

if ( A >= 0 && A <= 9 )
{
    Console.WriteLine("yaraqama");
}
else if ( A >= 10 && A <= 99 )
{
    Console.WriteLine("duraqama");
}
else if (A >= 100 && A <= 999)
{
    Console.WriteLine("seraqma");
}
else if (A >= 1000 && A <= 9999)
    Console.WriteLine("jorqama");*/





























