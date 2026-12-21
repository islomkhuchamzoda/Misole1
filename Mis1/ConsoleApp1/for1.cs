/*
//1
int n=4;
for (int i = 0; i < n; i++)
{
    Console.WriteLine(n);
}
//2
int a = 3;
int b = 8;
int n = 0;
for (int i = n; a <= b ; a++)
{
    Console.WriteLine(a);
    n++;
}

Console.WriteLine(n);
//3

int a = 1;
int b = 10;
int n = 0;
for (int i = b - 1; i > a ; i--)
{
    Console.WriteLine(i);
    n++;
}

Console.WriteLine(n);
//4

for (int i = 2; i <= 10; i++)
{
    Console.WriteLine(i);
}
//5

for  (var i = 0.1 ; i <= 1; i+= 0.1)
{
    i = Math.Round(i, 2);
    Console.WriteLine(20 * i);
}
//6
for (var i = 1.2; i <= 2.0; i += 0.1)
{
    i = Math.Round(i, 2);
    Console.WriteLine(20 * i);
}
//7

int A = 5;
int B = 8;

int N = 5;

for (int i = A; i <= B ; i++)
{
    N += i;
    Console.WriteLine(N);
}
//8

int a = 6;
int b = 8;

int c = 1;

for (int i = a; i <= b; i++)
{
    c *= i;
    Console.WriteLine(c);
}
//9

int A = 8;
int B = 10;
var P = 1;
for (int i = A; i <= B; i++)
{
    P += i * i;
}

Console.WriteLine(P);

//10

int N = 11;

double f1 = 0;

for (int i = 1; i <= N; i++)
{
    f1 += 1.0 / i;
}

Console.WriteLine(f1);
//11

int n = 5;

int f1 = 0;

for (int i = n; i <= 2 * n; i++)
{
    f1 = f1 + i * i;
}

Console.WriteLine(f1);
//12

int n = 10;

double f1 = 1;

for (int i = 1; i <= n; i++)
{
    f1 = f1  * (1 + i / 10.0);
}

Console.WriteLine(f1);
//13

int n = 5;

double a = 0;

for (int i = 1; i <= n; i++)
{
    a += Math.Pow(-1, i + 1) * (1 + i / 10.0);
}

Console.WriteLine(a);

//14

int a = 5;

int b = 0;

for (int i = 1; i <= a; i++)
{
    b = b + (2 * i - 1);
    Console.WriteLine(b);
}

//15

int a = 5;
int n = 3;

double b = 1;

for (int i = 1; i <= n; i++)
{
    b = b * a;
    Console.WriteLine(b);
}

//16

int a = 5;
int n = 3;

double b = 1;

for (int i = 1; i <= n; i++)
{
    b = b * a;
    Console.WriteLine(b);
}

//17

int A = 5;
int n = 3;

double p = 1;
double s = 1;

for (int i = 1; i <= n; i++)
{
    p = p * A;
    s = s + p;
}

Console.WriteLine(s);

//18

int a = 5;
int b = 3;

double p = 1;
double s = 1;

for (int i = 1; i <= b ; i++)
{
    p = p * a;
    s = s + Math.Pow(-1 , i) * p ;
}

Console.WriteLine(s);

//19

int n = 5;

double a = 1;

for (int i = 1; i <= n; i++)
{
    a = a * i;
}
Console.WriteLine(a);

//20

int a = 5;

double p = 1;
double s = 0;
for (int i = 1; i <= a; i++)
{
    p = p * i;
    s = s + p;
}

Console.WriteLine(s);

//21


int N = 3;

double f1 = 1;
double f2 = 1;

for (int i = 1; i <= N; i++)
{
    f2 *= i;
    f1 += 1.0 / f2;
}

Console.WriteLine(f1);

//22



int n = 3;
int b = 2;

double f1 = 1;
double f2 = 1;
double f3 = 1;

for (int i = 1; i <= n; i++)
{
    f3 *= b;
    f2 *= i;
    f1 *= f3 / f2;
}

Console.WriteLine(f1);

//23

int x = 5; 
int n = 4;

double f1 = x;
double f2 = x;

for (int i = 1; i <= n ; i++)
{
    f2 = -f2 * x * x / ((2 * i) * (2 * i + 1));
    f1 += f2;
}

Console.WriteLine(f1);

//24


int x = 3;
int n = 6;

double f1 = x;
double f2 = x;

for (int i = 1; i <= n; i++)
{
    f1 = - f2 * x * x / ((3 * i ) * ( 2 * i ) );
    f1 += f2;
}

Console.WriteLine(f1);

//25

int x = 1;
int n  = 3;

double f1 = 0;
double f2 = x;

for (int i = 1; i <= n ; i++)
{
    f1 += Math.Pow(-1, i - 1) * f2 / i ;
    f1 *= x;
}

Console.WriteLine(f1);

//26 

double X = 2; 
int n = 5;

double f1 = X;
double f2 = X;

for (int i = 1; i <= n; i++)
{
    X = Math.Pow(X, 1 * i + 1) / (2 * i + 1);
    f1 += X;
}

Console.WriteLine(f1);
//27

double x = 6;
int n = 3;

double f2 = 1;
double F1 = 1;

for (int k = 1; k <= n; k++)
{
    F1 *= (2.0 * k - 3) * x / (2.0 * k);
    f2 += Math.Pow(-1, k - 1) * F1;
}

Console.WriteLine(f2);

//28 

int x = 5; 
int n = 3;

double f1 = 1;
double f2 = 2;

for (int i = 1; i <= n; i++)
{
    f2 *= -(2 * i - 1) * x / (2 * i);
    f1 *= f2; 
}

Console.WriteLine(f1);

int a1 = 8;
int a2 = 5;
int a3 = 3;
int a4 = 4;

for (int i = 1; i <= a1; i++)
{
    a4 = ( 10 - 2 ) / a3 * a4;
}
Console.WriteLine(a4);


//29 

int f1 = 6;
int f2 = 4;
int f3 = 2;
int f4 = 6;

for (int i = 1; i <= f1; i++)
{
    int x = f2 + i * f4;
    double y = 1 - Math.Sin(x);
}

Console.WriteLine(f1);
//30 

int N = 6; 
int A = 3; 
int B = 2;
int H = 4;

for (int i = 1; i <= N; i++)
{
    int X = A + i * H;
    var f1 = 1 - Math.Sin(X);
}

Console.WriteLine(N);
//31

int n = 5;
double a = 2;

for (int i = 0; i <= n; i++)
{
    a = 2 + 1 / a;
    Console.WriteLine(a);
}
//32
int n = 5;
double a = 2;
for (int i = 1; i <= n; i++)
{
    a = (a + 1) / i;
    Console.WriteLine(a);
}
//33
 
int n = 5;
int f1 = 1;
int f2 = 2;

for (int i = 1; i <= n ; i++)
{
    int f3 = f1 + f2;
    f1 = f2;
    f2 = f3;
}

Console.WriteLine(f1);
Console.WriteLine(f2);

//34

int n = 5;

double f1 = 1;
double f2 = 1;

for (int i = 3; i <= n; i++)
{
    double f = ( f1 + 2 * f2 ) / i;
    f1 = f2;
    f2 = f;
}

Console.WriteLine(f1);
Console.WriteLine(f2);
//35

int n = 5;

int a1 = 1;
int a2 = 2;
int a3 = 3;

for (int i = 4; i <= n ; i++)
{
    int a = a3 + a2 - 2 * a1;
    a1 = a2;
    a2 = a3;
    a3 = a;
    Console.WriteLine(a);
    
}

//35

int n = 5;

int a1 = 1;
int a2 = 2;
int a3 = 3;

for (int i = 4; i <= n ; i++)
{
    int a = a3 - a2 - 2 * a1;
    a1 = a2;
    a2 = a3;
    a3 = a;
}

Console.WriteLine(a1);
Console.WriteLine(a2);
Console.WriteLine(a3);

//36

int n = 5;
int k = 2;

double f1 = 0;

for (int i = 1; i <= n; i++)
{
    double f2 = 1;
    for (int j = 1; j <=k; j++)
    {
        f2 *= i;
    }
    f1 += f2;
}

Console.WriteLine(f1);

//37 

int n = 5;

double f1 = 0;

for (int i = 1; i <= n; i++)
{
    f1 += Math.Pow(i, n - i + 1);
}

Console.WriteLine(f1);

//38 

int n = 5;

double f1 = 0;

for (int i = 1; i <= n; i++)
{
  f1 += Math.Pow(i, n - i + 1);  
}

Console.WriteLine(f1);

//39 

int n = 3;
int b = 5;

for (int i = n; i <=b; i++)
{
    for (int j = 1; j <= i ; j++)
    {
        Console.WriteLine(i);
    }
}
//40 

int a = 3;
int b = 6;
for (int i = a; i <= b; i++)
{
    for (int j = 1; j <= i - a - 1 ; j++)
    {
        Console.WriteLine(i);
    }
    
}*/














