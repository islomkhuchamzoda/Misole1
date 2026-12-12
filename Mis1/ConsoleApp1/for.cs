//1
/*
 int  K  =  5;
 int N = 4;
 for (int i = 0; i <  N;  i++)
 {
     Console.WriteLine(K);
 }
//2

int A = 3;
int B = 8;
int N = 0;
for (int i = N; A <= B ; A++)
{
    Console.WriteLine(A);
    N++;
}
Console.Write("N = " + N);
//3

//raqamho az console giridta shavand
int A = int.Parse(Console.ReadLine()); 
int B = int.Parse(Console.ReadLine());


// B kalon az A

int N = 0;
for (int i = B - 1; i >  A ; i--)
{
    Console.WriteLine(i);
    N++;
}

Console.WriteLine( " N = " + N );
 
//4

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"{i} кг = {10 * i}");
}
//5

for  (var i = 0.1 ; i <= 1; i+= 0.1)
{
    i = Math.Round(i, 2);
    Console.WriteLine($"{i} кг = somoni {20 * i}");
}

//6

for (var i = 1.2; i <= 2.0; i += 0.1)
{
    i = Math.Round(i, 2);
    Console.WriteLine($"{i} кг = somoni {20 * i}");
}
//7 

int A = 3;
int B = 7;

int F1 = 0;

for (int i = A; i <= B; i++)
{   
    F1 += i;
    Console.Write( $" { F1 } ");
}
//8
int A = 2;
int B = 5;

var P = 1;

for (int i = A; i <= B; i++)
{
    P *= i;
}

Console.WriteLine(P);
//9

int A = 2;
int B = 5;
var P = 1;
for (int i = A; i <= B; i++)
{
    P += i * i;
}

Console.WriteLine(P);
//10 


int N = 5;

double f1 = 0;

for (int i = 1; i <= N; i++)
{
    f1 += 1.0 / i;
}

Console.WriteLine(f1);
//11

int N = 2;
int S = 0;

for (int i = N; i <= 2 * N; i++)
{
    S = S + i * i;
}

Console.WriteLine(S);
//12


int N = 3;
double P = 1;

for (int i = 1; i <= N ; i++)
{
    P = P * (1 + i / 10.0);
}

Console.WriteLine(P);
//13

int N = 4;

double S = 0;

for (int i = 1; i <= N; i++)
{
    S += Math.Pow(-1, i + 1) * (1 + i / 10.0);
}

Console.WriteLine(S);
// 14

int N = 4;

int S = 0;

for (int i = 1; i <= N; i++)
{
    S = S + (2 * i - 1);
    Console.WriteLine(S);
}
//15
double A = 5;
int N = 3;

double P = 1;

for (int i = 1; i <= N; i++)
{
    P = P * A;
    Console.WriteLine(P);
}
//16

double A = 5;
int N = 3;

double P = 1;

for (int i = 1; i <= N; i++)
{
    P = P * A;
    Console.WriteLine(P);
}

//17 

double A = 5;
int N = 3;

double P = 1;
double S = 1;

for (int i = 1; i <= N; i++)
{
    P = P * A;
    S = S + P;
}

Console.WriteLine(S);
//18 

double A =5;
int N = 3;

double P = 1;
double S = 1;

for (int i = 1; i <= N; i++)
{
    P = P * A;
    S = S + Math.Pow(-1, i) * P;
}

Console.WriteLine(S);
//19 

int N = 5;

double P = 1;

for (int i = 1; i <= N; i++)
{
    P = P * i;
}

Console.WriteLine(P);
//20

int N = 4;

double P = 1;
double S = 0;

for (int i = 1; i <= N; i++)
{
    P = P * i;
    S = S + P;
}

Console.WriteLine(S);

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

int N = 3;
int X = 2; 

double f1 = 1;
double f2 = 1;
double f3 = 1;

for (int i = 1; i <= N; i++)
{
    f3 *= X;
    f2 *= i;
    f1 += f3 / f2;
}

Console.WriteLine(f1);
//23

double X = 2;
int N = 5;

double f1 = X;
double f2 = X;

for (int i = 1; i <= N; i++)
{
    f2 = -f2 * X * X / ((2 * i) * (2 * i + 1));
    f1 += f2;
}

Console.WriteLine(f1);
//24


double X = 2;
int N = 5;

double f1 = X;
double f2 = X;

for (int i = 1; i <= N; i++)
{
    f2 = -f2 * X + X / ((3 * i) * (2 * i));
    f1 += f2;
}

Console.WriteLine(f1);

//25

double X = 0.5;
int N = 3;

double f1 = 0;
double f2 = X;

for (int i = 1; i <= N; i++)
{ 
    f1 += Math.Pow(-1, i - 1) * f2/ i;
    f1 *= X;
}

Console.WriteLine(f1);

//26

double X = 0.5;
int N = 3;

double f1 = X;
double f2 = X;

for (int i = 1; i <= N; i++)
{ 
    X = Math.Pow(X, 1 * i + 1) / (2 * i + 1);
    f1 += X;
}

Console.WriteLine(f1)
//27

double X = 5;
int N = 3;

double S = 1;
double F1 = 1;

for (int k = 1; k <= N; k++)
{
    F1 *= (2.0 * k - 3) * X / (2.0 * k);
    S += Math.Pow(-1, k - 1) * F1;
}

Console.WriteLine(S);

//28 

double X = 5;
int N = 3 ;

double f1 = 1;
double f2 = 1;

for (int i = 1; i < N; i++) 
{
    
    f2 *= -(2 * i - 1) * X / (2 * i);
    f1 += f2;
    
}
Console.WriteLine(f1); 

//29

int A = 2;
int B = 4;
int N = 10;
int H = 6;

for (int i = 1; i <= N; i++)
{
    H = (10 - 2 ) / N + H ;
}

Console.WriteLine(H);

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

int N = 5;
double A = 2;
for (int K = 1; K <= N; K++)
{
    A =  2 + 1 / A;
    Console.WriteLine(A);
}
//32


int N = 5 ;

double A = 1;

for (int K = 1; K <= N; K++)
{
    A = (A + 1) / K;
    Console.WriteLine(A);
}
//33

int N = 5;

int f1 = 1;
int f2 = 1;

for (int k = 3; k <= N; k++)
{
    int f3 = f1 + f2;
    f1 = f2;
    f2 = f3;
}
Console.Write(f1);
Console.WriteLine(f2);
//34
int N = 5;
double A1 = 1;
double A2 = 2;

for (int K = 3; K <= N; K++)
{
    
    double A = (A1 + 2 * A2) / 3;
    A1 = A2;
    A2 = A;
    
}
Console.WriteLine(A1);
Console.WriteLine(A2);
//35

int N = 5;
int a1 = 1;
int a2 = 2; 
int a3 = 3;
        
       
for (int k = 4; k <= N; k++)
{
    int a = a3 + a2 - 2 * a1;
    a1 = a2;
    a2 = a3;
    a3 = a;
}

Console.WriteLine(a1);
Console.WriteLine(a2);
Console.WriteLine(a3);
//36
    
int N = 5;
int K = 3;

double f1 = 0;

for (int i = 1; i <= N; i++)
{
    double f2 = 1;
    for (int j = 1; j <= K; j++)
    {
        f2 *= i;
    }
    f1 += f2;
}
Console.WriteLine(f1);
//37
int N = 5;

double F1 = 0;

for (int i = 1; i <= N; i++)
{
    F1 += Math.Pow(i, N - i + 1);
}

Console.WriteLine(F1);

//38

     int N = 5;
{
    
    double f1 = 0;
    
    for (int i = 1; i <= N; i++)
    { 
        f1 += Math.Pow(i, N - i + 1);
    }
    Console.WriteLine(f1);
}

//39
int A = 3;
int B = 10;

for (int i = A; i <= B; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write(i);
    }
}
//40

int A = 3;
int B = 5;

for (int i = A; i <= B; i++)
{
    for (int j = 1; j <= i - A + 1; j++)
    {
        Console.Write(i );
    }
}*/
