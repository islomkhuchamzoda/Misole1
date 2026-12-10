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

Console.WriteLine(f1);*/
//23
