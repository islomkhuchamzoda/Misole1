/*int a = 15;
int b = 10;

do
{
    a = a - b;
}
while (a >= 0);

Console.WriteLine(a);
//2
int a = 15;
int b = 5;

int i = 0;

while (a >= b)
{
    a = a - b;
    i++;
}

Console.WriteLine(i);
//3

int n = 15;
int k = 5;

int i = 0;

while (n >= k)
{
    n = k - n;
    i = i = 1;
}

Console.WriteLine(n);
Console.WriteLine(i);
//4

int n = 10;

while (n % 3 == 0)
{
    n = n / 3;
}

if (n == 1)
    Console.WriteLine("TRUE");
else
{
    Console.WriteLine("FALSE");
}
//5

int n  = 15;
int k = 0;

while (n > 1)
{
    n = n / 2;
    k++;
}

Console.WriteLine(k);
//6
int n = 10;

int k = 1;

while (n > 0)
{
    k = k * n;
    n = n - 2;

}

Console.WriteLine(k);
//7


int n = 20;
int k = 10;

while (k * k <= n )
{
    k = k + k;
}

Console.WriteLine(k);

//8

int n = 15;
int k = 5;

while (true)
{
    if (k * k >= n)
    {
        Console.WriteLine(--k);
        break;
    }
    k++;
}

Console.WriteLine(k);

//9

int n = 15;

int k = 0;
int p = 1;

while (k <= n)
{
    p *= 3;
    k++;
}

Console.WriteLine(k);

//10

int n = 25;

int k = 0;
int p = 1;

while (k * 3 < n)
{
    p *= 2;
    k++;
}

Console.WriteLine(k);

//11

int n = 25;
int k = 0;
int f = 0;
while (f < n)
{
    k++;
    f += k;
}

Console.WriteLine(f);
Console.WriteLine(n);

//12

int n = 20;
int k = 0;
int f = 0;

while (f < n)
{
    k++;
    f *= k;
}

Console.WriteLine(k);
Console.WriteLine(f);

//13

double n = 10;

int k = 0;
double f = 0;

while (f <= n)
{
    k++;
    f += 1.0 / k;
}

Console.WriteLine(k);
Console.WriteLine(f);
//14

int n = 20;

int k = 0;
double f = 0;

while (f + 1.0 / (k + 1  ) <= n)
{
    k++;
    f+=1.0 / k;
}

Console.WriteLine(k);
Console.WriteLine(f);

//15

int p = 10;
int s = 1000;
int k = 0;

while (s <= 1100)
{
    s += s * p / 100;
    k++;
}

Console.WriteLine(k);
Console.WriteLine(s);
//16

int P = 10;
int S = 50;
int K = 0;

while (S <= 200)
{
    S += S * P / 150;
    K++;
}

Console.WriteLine(K);
Console.WriteLine(S);

//17

int n = 12345;

while (n > 0)
{
    Console.WriteLine(n % 10);
    n /= 10;
}

//18

int n = 12345;

int F1 = 0;
int f2 = 0;

while (n > 0)
{
    F1 += n % 10;
    f2++;
    n /= 10;
}

Console.WriteLine( F1 );
Console.WriteLine( f2 );

//19

int n = 12345;

while (n > 0)
{
    Console.WriteLine(n % 10);
    n /= 10;
}

//20

int n = 12345;
bool f1 = false;

while (n > 0)
{
    if (n % 10 == 2)
    {
        f1 = true;
    }
    n /= 10;
}
if (f1)
    Console.WriteLine("TRUE");
else
    Console.WriteLine("FALSE");
//21

int n = 12353;
bool f = false;
while (n > 0 && f)
{
    if (n % 10 % 2 ==1)
    {
        f = true;
    }
    n /= 10;
}

Console.WriteLine(f);
//22

int n = 7;
int i = 2;
bool f = true;
while ( i  <  n)
{
    if (n % i == 0)
    {
        f = false;
        break;
    }
    i++;
}

Console.WriteLine(f);

//23
int n = 25;
int f = 15;

while (f != 0)
{
    int f1 = n % f;
    n = f;
    f = f1;
}

Console.Write("NOD > " );
Console.WriteLine(n);
//24

int n = 3;

int f1 = 1;
int f2 = 1;
int f = 1;

while (f < n)
{
    f = f1 + f2;
    f1 = f2;
    f2 = f;
}

Console.WriteLine(f == n);
//25

int n = 55;

int f1 = 1;
int f2 = 1;
int f = 1;

while (f <= n)
{
    f = f1 + f2;
    f1 = f2;
    f2 = f;
}

Console.WriteLine(f);
//26

int n = 2;

int f1 = 1;
int f2 = 1;
int f = 1;

while (f <0)
{
    f = f1 + f2;
    f1 = f2;
    f2 =f;
}

Console.WriteLine(f);
//27

int n = 55;

int f1 = 1;
int f2 = 1;
int f = 1;
int k = 2;

while (f < n)
{
    f = f1 + f2;
    f1 = f2;
    f2 = f;
    k++;
}

Console.WriteLine(k);
//28 

double f1 = 10 ;

int k = 2;
double a = 2;         
double a1 = 2 + 1 / a; 

while (Math.Abs(a1 - a) >= f1)
{
    a = a1;
    a1 = 2 + 1 / a1;
    k++;
}

Console.WriteLine(k);
Console.WriteLine(a1);
Console.WriteLine(a);
//29 

double f1 =15;

double a2 = 1; 
double a1 = 2; 
double a = (a2 + 2 * a1) / 3; 
int k = 3;

while (Math.Abs(a - a1) >= 15)
{
    a2 = a1;
    a1 = a;
    a = (a2 + 2 * a1) / 3;
    k++;
}

Console.WriteLine( k);
Console.WriteLine( a1);
Console.WriteLine( a);
//30 

int a = 15;
int b = 10;
int c = 5;

double A1 = a;
int A2 = 0;
while (A1 >= c)
{
    A1 -= c;
    A2++;
}


double B1 = b;
int B2 = 0;
while (B1 >= c)
{
    B1 -= c;
    B2++;
}

int A3 = 0;
int i = 0;
while (i < A2)
{
    A3 
        += B2;
    i++;
}

Console.WriteLine(A3);