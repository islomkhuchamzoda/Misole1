//1
/*
int a = 17;
int b = 5;

do
{
    a = a - b;
}
while(a >= b);
Console.WriteLine(a);
//2

int A = 15;
int B = 5;

int i = 0;

while (A >= B)
{
    A = A - B;
    i++;
}

Console.WriteLine(i);

//3

int K = 20;
int N = 15;

int i = 0;

while (N >= K)
{
    N = N - K;
    i = i + 1;
}

Console.WriteLine(N);
Console.WriteLine(i);

//4
int N = 9;

while (N % 3 == 0)
{
    N = N / 3;
}

if (N == 1)
    Console.WriteLine("TRUE");
else
    Console.WriteLine("FALSE");
  
//5


int N = 32 ;

int K = 0;



while ( N > 1 )
{
    N = N / 2;
    K++;
  
}

Console.WriteLine(K);


//6
int N = 6;

int p = 1;


while (N > 0)
{
    p = p * N;
    N = N - 2;
}

Console.WriteLine(p);


//7

int N = 16;

int K = 1;

while (K * K <= N)
{
    K = K + K;
}

Console.WriteLine(K);


//8 

int N = 16;

int K = 1;

while (true)
{
    if (K * K >= N)
    {
        Console.WriteLine(--K);
        break;
    }
    K++;
}

Console.WriteLine(K);

//9


int N = 16;

int K = 0;
int p = 1; 

while (p <= N)
{
    p *= 3;
    K++;
}

Console.WriteLine(K);
    
//10

int N = 26 ;

int K = 0;
int p = 1; 

while (p * 3 < N)
{
    p *= 3;
    K++;
}

Console.WriteLine(K);

//11

int N = 10;
int K = 0;
int f1 = 0;

while (f1 < N)
{
    K ++;
    f1+=K;
}

Console.WriteLine(f1);
Console.WriteLine(K);
//12

int N = 10;
int K = 0;
int F1 = 0;
while (F1 + K + 1 <= N)
{
    K++;
    F1 +=K;

}

Console.WriteLine(F1);
Console.WriteLine(K);
//13

double A = 10;

int K = 0;
double F1 = 0;

while (F1 <= A)
{
    K++;
    F1+= 1.0 / K;
}

Console.WriteLine(K);
Console.WriteLine(F1);
//14

int n = 10;

int K = 0;
double f1 = 0; 

while (f1 + 1.0 / (K + 1) < n)
{
    K++;
    f1+= 1.0 / K;
}

Console.WriteLine(K);
Console.WriteLine(f1);

//15


int P = 10;
int S = 1000; 
int K = 0; 

while (S <= 1100)
{
    S += S * P / 100;
    K++;
}

Console.WriteLine( K);
Console.WriteLine( S);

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

int N = 12345;

while (N > 0)
{
    Console.Write(N % 10);
    N /= 10;
}

//18 

int N = 12345;

int F1 = 0; 
int f2 = 0;   

while (N > 0)
{
    F1 += N % 10;
    f2++;
    N /= 10;
}

Console.WriteLine( F1);
Console.WriteLine( f2);

//19 

int A = 12345;

while (A > 0)
{
    Console.Write(A % 10);
    A /= 10;
}

//20

int N = 12345;
bool f1 = false; 

while (N > 0)
{
    if (N % 10 == 2)
    {
        f1 = true;
    }
    N /= 10;
}
if (f1)
    Console.WriteLine("TRUE");
else
    Console.WriteLine("FALSE");

//21

int N = 13579;

bool F1 = false;

while (N > 0 && F1)
{
    if (N % 10 % 2 == 1)
    {
        F1 = true;
    }
    N /= 10;
}

Console.WriteLine(F1);

//22
int N = 7;
int i = 2;
bool F1 = true;

while (i < N)
{
    if (N % i == 0)
    {
        F1 = false;
        break;
    }
    i++;
}

Console.WriteLine(F1);

//23
  


int A = 24 ;

int B = 18;

while (B != 0)
{
    int f1 = A % B;
    A = B;
    B = f1;
}

Console.Write("NOD > ");
Console.WriteLine(A);


//24


int N = 17711;

int f1 = 1; 
int f2 = 1; 
int f = 1;  

while (f < N)
{
    f = f1 + f2;
    f1 = f2;
    f2 = f;
}

Console.WriteLine(f == N);

//25

int N = 55;

int f1 = 1;
int f2 = 1;
int f = 1;

while (f <= N)
{
    f = f1 + f2;
    f1 = f2;
    f2 = f;
}

Console.WriteLine(f);

//26

int N = 13;

int f1 = 1;
int f2 = 1;
int f = 1;

while (f < N) 
{
    f = f1 + f2;
    f1 = f2;
    f2 = f;
}

Console.WriteLine(f);
//27 

int N = 13;

int f1 = 1; 
int f2 = 1;
int f = 1;
int k = 2;

while (f < N ) 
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

int A = 15;
int B = 10;
int C = 5;

double A1 = A;
int A2 = 0;
while (A1 >= C)
{
    A1 -= C;
    A2++;
}


double B1 = B;
int B2 = 0;
while (B1 >= C)
{
    B1 -= C;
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

Console.WriteLine(A3);*/











