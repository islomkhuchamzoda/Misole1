//1
/*byte a = 25;
bool b = a > 0;
bool c = a < 0;
Console.WriteLine(b);
Console.WriteLine(c);
//2

byte a1 = 4;
bool b2 = a1 % 2 != 0;
Console.WriteLine(b2);
//3

byte a = 3;
bool b = a % 2 == 0;
Console.WriteLine(b);
//4

byte a = 3; 
byte b = 3;

bool c = a > 2 && b <= 3;
Console.WriteLine(c);
//5

byte A = 10;
byte B = 20;
bool c =  A >= 0 || B < - 2;
Console.WriteLine(c);
//6

byte A = 10;
byte B = 15;
byte C = 20;
bool D = A < B && B < C; 
Console.WriteLine(D);
//7

byte A = 10;
byte B = 15;
byte C = 20;
bool F =  (A < B && B < C) || (C < B && B < A);
Console.WriteLine(F);
//8

byte A = 3;
byte B = 3;
bool c = A % 2 != 0 && B % 2 != 0;
Console.WriteLine(c);
//9

byte A = 4;
byte B = 4;
bool c = A % 2 != 0 || B % 2 != 0;
Console.WriteLine(c);
//10


byte A = 4;
byte B = 3;
bool c = (A % 2 != 0) != (B % 2 != 0);
Console.WriteLine(c);
//11

byte A = 4;
byte B = 4;
bool S = A % 2 == B % 2;
Console.WriteLine(S);
//12

byte A = 10;
sbyte B = 15;
byte C = 20;

bool s = A > 0 && B > 0 && C > 0; 
Console.WriteLine(s);
//13

sbyte A = - 3;
sbyte B = -3;
sbyte C = -3;

bool f =  A > 0 || B > 0 || C > 0;
Console.WriteLine(f);
//14

sbyte A = -10;
byte B = 15;
byte C = 20;
bool f1 = (A > 0); 
bool f2 = (B > 0);
bool f3 = (C > 0);
Console.WriteLine($"{f1} {f2} {f3}");
//15

sbyte A = -10;
sbyte B = 15;
byte C = 20;

bool f1 = (A > 0); 
bool f2 = (B > 0);
bool f3 = (C > 0);

Console.WriteLine($"{f1} {f2} {f3}");
//16

byte A = 10;
bool b = A >= 10 && A <= 99 && A % 2 == 0;
Console.WriteLine(b);
//17

short A = 15;
bool b = A >= 100 && A <= 999 && A % 2 != 0;
Console.WriteLine(b);
//18

byte A = 10;
byte B = 15;
byte C = 20;
 
bool f1 =  A == B || A == C || B == C;
Console.WriteLine(f1);
//19

byte A = 10;
byte B = 15;
byte C = 20;

bool f1 = A + B == 0 || A + C == 0 || B + C == 0;

Console.WriteLine(f1);
//20

byte A = 123;

bool f1 = A / 100 != A / 10 % 10;
bool f2 = A / 100 != A % 10; 
bool f3 =  A / 10 % 10 != A % 10;
Console.WriteLine($"{f1},{f2},{f3}");
//21

byte A = 123;

bool f1 = A / 100 != A / 10 % 10;
bool f2 = A / 100 != A % 10; 
bool f3 =  A / 10 % 10 != A % 11;
Console.WriteLine($"{f1},{f2},{f3}");
//22

bute n = 123;

int a = n / 100;
int b = n / 10 % 10;
int c = n % 10;
bool f1  = (a < b && b < c) || (a > b && b > c);
Console.WriteLine(f1);
//23

var n = 1221;

int a = n / 1000;
int b = n / 100 % 10;
int c = n / 10 % 10;
int d = n % 10;

bool f1 = a == d && b == c;

Console.WriteLine(f1);
//24

byte A = 15;
byte B = 25;
byte C = 30;

double D = B * B - 4 * A * C;

Console.WriteLine(D >= 0);
//25

var x = -3.5;
byte y = 5;
bool f1 = x < 0 &&  y > 0;
Console.WriteLine(f1);
//26

var x = 3;
byte y = 5;
bool f1 = x > 0 && y < 0;
Console.WriteLine(f1);
//27

var x = -3;
byte y = 5;
bool f1 = x < 0 && y > 0;
bool f2 = x < 0 && y < 0;
Console.WriteLine($"{f1}, {f2}");
//28

var x = 3;
byte y = 5;

bool f1 = (x > 0 && y > 0) || (x < 0 && y < 0);
Console.WriteLine(f1);
//29 

var x = 6.1; 
var y = 3.3;
byte x1=5;
byte x2=6;
byte y1=5;
byte y2=6;
bool f1 = (x > x1) && (x < x2) && (y < y1) && (y > y2) ;
Console.WriteLine(f1);
//30

byte a = 5; 
byte b = 5;
byte c = 5;
bool f1 = a == b && a == c;
Console.WriteLine(f1);
//31

byte a = 5; 
byte b = 5;
byte c = 5;

bool f1 =  a == b || a == c || b == c;
Console.WriteLine(f1);*/
//32

byte a = 3;
byte b = 4;
byte c = 5;

bool f1 = Math.Pow(a, 2) + Math.Pow(b, 2) == Math.Pow(c, 2) ||
          Math.Pow(a, 2) + Math.Pow(c, 2) == Math.Pow(b, 2) ||
          Math.Pow(b, 2) + Math.Pow(c, 2) == Math.Pow(a, 2);

Console.WriteLine(f1); 
//33

/* byte a = 3;
byte b = 4;
byte c = 5;

bool f1 =  a + b > c && a + c > b && b + c > a;
Console.WriteLine(f1);
//34

byte x = 10;
byte y = 10;

bool f1 = (x + y) % 2 == 1;
Console.WriteLine(f1);
//35

byte x1 = 1;
byte x2 = 2;
byte y1 = 3;
byte y2 = 4;

bool f1 = (x1 + y1) % 2 == (x2 + y2) % 2;
Console.WriteLine(f1);
//36

byte x1 = 2;
byte x2 = 2;
byte y1 = 3;
byte y2 = 4;

bool  f1 = x1 == x2 || y1 == y2;
Console.WriteLine(f1);
//37

byte x1 = 2;
byte x2 = 2;
byte y1 = 3;
byte y2 = 4;
 
bool f1 =   Math.Abs(x1 - x2) <= 1 && Math.Abs(y1 - y2) <= 1;
Console.WriteLine(f1);
//38

byte x1 = 2;
byte x2 = 2;
byte y1 = 4;
byte y2 = 4;

 bool f2 = Math.Abs(x1 - x2) == Math.Abs(y1 - y2);

Console.WriteLine(f2);
//39 

byte x1 = 5;
byte x2 = 4;
byte y1 = 2;
byte y2 = 4;

bool f2 = x1 == x2 || y1 == y2 || Math.Abs(x1 - x2) == Math.Abs(y1 - y2);
Console.WriteLine(f2);

//40 

byte x1 = 5;
byte x2 = 2;
byte y1 = 2;
byte y2 = 2;

bool f2 = Math.Abs(x1 - x2) == 2 && Math.Abs(y1 - y2) == 1 ||
          Math.Abs(x1 - x2) == 1 && Math.Abs(y1 - y2) == 2;
Console.WriteLine(f2);*/

