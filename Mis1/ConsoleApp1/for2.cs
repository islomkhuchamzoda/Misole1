/*
//1
 int k = 5;
for (int i = 0; i <=k; i++)
{
    Console.WriteLine(k);
}
//2

int a = 5;
int b = 10;
int n = 0;

for (int i = n; a <= b; a++)
{
    Console.WriteLine(a);
    n++;
}

//3

int a = 1; 
int b = 10;
int n = 0;
for (int i = b-1; i > a; i--)
{
    Console.WriteLine(i);
}
//4

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine(i);
}

//5

for (int i = 0.1; i <= 1; i+= 0.1)
{
    i = Math.Round(i, 2);
    Console.WriteLine(i);
}

//6 

for (var i = 1.2; i <= 2.0; i += 0.1)
{
    i = Math.Round(i, 2); 
    Console.WriteLine(i);
}

//7

int a = 10;
int b = 20;
for (int i = a; i <=b; i++)
{
    Console.WriteLine(i);
}

//8 

int a = 10;
int b = 20;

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
    Console.WriteLine(P);
}

//10

int n = 6; 

double b = 0;

for (int i = 1; i <n ; i++)
{
    b += 1.0 / i;
}
Console.WriteLine(b);
//11

int n = 5;

int f1 = 0;

for (int i = n; i <= 2 * n; i++)
{
    f1 = f1 + i + i;
    Console.WriteLine(f1);
}


//12

int n = 5;

double f1 = 1;

for (int i = 1; i <= n; i++)
{
    f1 = f1 * (1 + i / 10.0);
    Console.WriteLine(f1);
}

//13

int n = 5;

double f1 = 0;

for (int i = 1; i <=n; i++)
{
    f1 += Math.Pow(1, i + 1) * (1 + i / 10.0);
   Console.WriteLine(f1);
}
//14

int n = 5;

int b = 0 ;

for (int i = 1; i <n ; i++)
{
    b = b + (2 * i - 1);
    Console.WriteLine(b);
}
//15

int n = 5;
int b = 3;

for (int i = 1; i < n ; i++)
{
    b = b * n;
    Console.WriteLine(b);
}
//16

int a = 5;
int b = 3;

double c = 1;

for (int i = 1; i < a ; i++)
{
    b = b * a;
    Console.WriteLine(b);
}

//17 

int a = 5; 
int b = 0;

double c = 1;
double d = 1;

for (int i = 1; i <=a ; i++)
{
    c = c * a;
    d = d + c;
}

Console.WriteLine(c);

//18 

int n = 5; 
int b = 3;

double c = 1;
double d = 1;

for (int i = 1; i <= n; i++)
{
    c = c * n;
    d = d + Math.Pow(1, i) * i;
}

Console.WriteLine(d);

//19 

int n = 5;

double a = 1;

for (int i = 1; i <=n; i++)
{
    a = a * i;
}

Console.WriteLine(a);

//20 

int a = 5;

double c = 1;
double d = 1;

for (int i = 1; i <=a; i++)
{
    c = c * i;
    d = d + c;
}

Console.WriteLine(d);
//21

int n = 1;

double f1 = 1;
double f2 = 2;

for (int i = 1; i <=n; i++)
{
    f2 *= i;
    f1 += 1.0 / f2;
}

Console.WriteLine(f1);

//22

int n = 5;
int a = 3;

double f1 = 1;
double f2 = 1;
double f3 = 1;

for (int i = 1; i <= n; i++)
{
    f3 *= a;
    f2 *= i;
    f1 *= f3 / f2; 
}

Console.WriteLine(f1);

//23

int x = 5;
int n = 3;

double f1 = x;
double f2 = x;

for (int i = 1 ; i <= n; i++)
{
    f2 = -f2 * x * x / ((2 * i) * (2 * i + 1));
    f1 += f2;
}

Console.WriteLine(f1);

//24

int x = 5;
int n = 3;

double f1 = x;
double f2 = n;

for (int i = 1; i <= n; i++)
{
    f1 = - f2 * x * x / ((3 * i ) * (2 * i) );
    f1 += f2;
}

Console.WriteLine(f1);


//25

int x = 5;
int n = 3;

double f1 = 0;
double f2 = x;

for (int i = 1; i <= n ; i++)
{
    f1 += Math.Pow(-1,  i - 1 ) * f2 / i;
    f1 *= x;
}

Console.WriteLine(f1);

//26 

double x = 3;
double n = 5;

double f1 = x;
double f2 = x;

for (int i = 1; i <= n; i++)
{
    x = Math.Pow(x, 1 * i + 1) / ( 2 * i + 1);
    f1 += x;
}

Console.WriteLine(f1);

//27 

double x = 5;
int n = 3;

double f1 = 1;
double f2 = 1;

for (int i = 1; i <= n; i++)
{
 
    f1 *= (2.0 * i - 3) * x / (2.0 * i);
    f2 += Math.Pow(-1, i - 1) * f1;   
}

Console.WriteLine(f2);

//28 

int x = 5;
int n = 3;

double f1 = 1;
double f2 = 1;

for (int i = 1; i <=n ; i++)
{
    f2 *= -(2 * i - 1) * x / (2 * i);
    f1 *= f2;
}

Console.WriteLine(f1);

//29 

int n = 10;
int a = 5;
int b  = 4;

for (int i = 1; i <= n ; i++)
{
    b = (10 - 2) / a * b;
}

Console.WriteLine(b);

//30 

int f1 = 6;
int f2 = 4;
int f4 = 6;

for (int i = 1; i <= f1; i++)
{
    int x = f2 + i * f4;
    double y = 1 - Math.Sin(x);
}

Console.WriteLine(f1);

//31

int n = 5;
double a = 3;

for (int i = 1; i <= n; i++)
{
    a = 2 + 1 / a;
    Console.WriteLine(a);
}

// 32 
int n = 5;
double a = 2;

for (int i = 1; i <= n ; i++)
{
    a = (a * 1) / i;
    Console.WriteLine(a);
}
// 33 

int n = 5; 
int f1 = 1;
int f2 = 1;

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

for (int i = 1; i <= n; i++)
{
    double f = ( f1 + 2 * f2  ) / i;
    f1  = f2;
    f2 = f;
}

Console.WriteLine(f1);
Console.WriteLine(f2);

//35 

int n = 5;

int a = 1;
int b = 2;
int c = 3;

for (int i = 1; i <= n ; i++)
{
    int a1 = c + b - 2 * a;
    a = b;
    b = c;
    c = a;
}

Console.WriteLine(a);

//36 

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

//37 

int n = 5;
int x = 2;

double f1 = 0;

for (int i = 1; i <= n; i++)
{
    double f2 = 1;
    for (int j = 1; j <=x; j++)
    {
        f2 *= i;
    }
    f1 += f2;
}

Console.WriteLine(f1);

//38 


int n = 5;

double f1 = 0;

for (int i = 1; i <=n; i++)
{
    f1 = Math.Pow(i, n - i + 1 );
}

Console.WriteLine(f1);

//39 

int n = 5;
int x = 10;

for (int i = n; i <= x; i++)
{
    for (int a = 1; a <= i; a++)
    {
        Console.WriteLine(i);
    }
}
//40
int a = 3; 
int b = 9;
for (int i = a; i < b; i++)
{
    for (int j = 1; j <= i- a - 1 ; j++)
    {
        Console.WriteLine(i);
    }
}
*/

















