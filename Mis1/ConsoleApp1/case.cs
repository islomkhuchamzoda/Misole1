//1

/* byte K = 6;

switch (K)
{
    case 1:
        Console.WriteLine("dushanbe");
        break;
    case 2:
        Console.WriteLine("seshanbe");
        break;
    case 3:
        Console.WriteLine("chorhanbe");
        break;
    case 4:
        Console.WriteLine("panjshanbe");
        break;
    case 5:
        Console.WriteLine("juma");
        break;
   case 6:
       Console.WriteLine("shanbe");
        break;
   default:
       Console.WriteLine("yakshanbe");
        break;
}
//2

 byte K = 1;
switch (K)
{
    case 1:
        Console.WriteLine("плохо");
        break;
    case 2:
        Console.WriteLine("неудовлетворительно");
        break;
    case 3 :
        Console.WriteLine("удовлетворительно");
        break;
    case 4 :
        Console.WriteLine("хорошо");
        break;
    case 5 :
        Console.WriteLine("отлично");
       break;
    default:
        Console.WriteLine("ошибка");
        break;
}

//3

byte A = 2;
switch (A)
{
    case  1 :
    case  2 :
    case 12 :
        Console.WriteLine("zima");
    break;
    case 3 : 
    case 4 :
    case 5 :
        Console.WriteLine("vesna");
        break;
    case 6 : 
    case 7 :
    case 8 :
        Console.WriteLine("leto");
        break;
    case 9 : 
    case 10 : 
    case 11 :
        Console.WriteLine("osen");
        break;
     default:
        Console.WriteLine("sezona net");
        break;
}
//4
byte A =  6;
switch (A)
{
    case 1:
    case 3: 
    case 5: 
    case 7:
    case 8:
    case 10:
    case 12: 
        Console.WriteLine("31-ruz" );
        break;
    case 4:
    case 6:
    case 9: 
    case 11:
        Console.WriteLine("30-ruz" );
        break;
    case 2:
        Console.WriteLine("28-ruz");
        break;
}
//5

byte a = 15;  
byte b = 15;
int p = int.Parse(Console.ReadLine());
switch (p)
{
    case 1:
        Console.WriteLine(a + b);
        break;
    case 2:
        Console.WriteLine(a - b);
        break;
    case 3:
        Console.WriteLine(a * b);
        break;
    case 4:
        Console.WriteLine(a / b);
        break;
    case 5:
        Console.WriteLine(a % b);
        break;
}
//6
byte A = 45;
int N = int.Parse(Console.ReadLine());
switch (N)
{
    case 1:
        Console.WriteLine(A / 10);
        break;

    case 2:
        Console.WriteLine(A * 1000);
        break;

    case 3:
        Console.WriteLine(A * 1 );
        break;

    case 4:
        Console.WriteLine(A / 1000);
        break;

    case 5:
        Console.WriteLine(A / 100);
        break;
}
//7

int N = int.Parse(Console.ReadLine());
double A = 15;

switch (N)
{
    case 1:
        Console.WriteLine(A);
        break;

    case 2:
        Console.WriteLine(A / 1000000);
        break;

    case 3:
        Console.WriteLine(A / 1000);
        break;

    case 4:
        Console.WriteLine(A * 1000);
        break;

    case 5:
        Console.WriteLine(A * 100);
        break;
}
//8 

int D = 31;
int M = 4;

switch (M) 
{
    case 1:
        Console.WriteLine(D = 31);
        Console.WriteLine(M = 12);
        break;
    case 2:
        Console.WriteLine(D = 31);
        Console.WriteLine(M = 1);
        break;
    case 3:
        Console.WriteLine(D = 28);
        Console.WriteLine(M = 2);
        break;
    case 4:
        Console.WriteLine(D = 31);
        Console.WriteLine(M = 3);
        break;
    case 5:
        Console.WriteLine(D = 30);
        Console.WriteLine(M = 4);
        break;
    case 6:
        Console.WriteLine(D = 31);
        Console.WriteLine(M = 5);
        break;
    case 7:
        Console.WriteLine(D = 30);
        Console.WriteLine(M = 6);
        break;
    case 8:
        Console.WriteLine(D = 31);
        Console.WriteLine(M = 7);
        break;
    case 9:
        Console.WriteLine(D = 31);
        Console.WriteLine(M = 8);
        break;
    case 10:
        Console.WriteLine(D = 31);
        Console.WriteLine(M = 9);
        break;
    case 11: 
        Console.WriteLine(D = 31);
        Console.WriteLine(M = 10);
        break;
    case 12:
        Console.WriteLine(D = 30);
        Console.WriteLine(M = 11);
        break;
    }
//9

int D = 10;
int M = 9;


switch (M)
{
    case 1:
    case 3:
    case 5:
    case 7:
    case 8:
    case 10:
    case 12:
        Console.WriteLine($"ruz {++D}");
        Console.WriteLine($"moh  {++M}");
        break;
    case 4:
    case 6:
    case 9:
    case 11:
        Console.WriteLine($"ruz {++D}");
        Console.WriteLine($"moh {++M}");
        break;

    case 2:
        Console.WriteLine($"ruz {++D}");
        Console.WriteLine($"moh {++M}");
        break;
}
//10
int N = 2;
switch (N)
{
    case 0:
        Console.WriteLine("продолжать движение");
        break;
    case 1:
        Console.WriteLine("jap");
        break;
    case 2:
        Console.WriteLine("rost");
        break;
}
//11

int A = 1;

switch (A)
{
    case 0 :
        Console.WriteLine("jap");
        break; 
    case 1 :
        Console.WriteLine("rost");
        break;
    case 2 :
        Console.WriteLine("180°");
        break;
}

//12

int R = 4;

switch (R)
{
    case 1 :
        Console.WriteLine(R);
        break;
    case 2 :
        Console.WriteLine( 2 * R );
        break;
    case 3 :
        Console.WriteLine( 2 * Math.PI * R) ;
        break;
    case 4 :
        Console.WriteLine (Math.PI * Math.Pow(R, 2)); 
        break;
    default:
        Console.WriteLine("owibka");
        break;
}

//13
int a = 4;
switch (a)
{
    case 1:
        Console.WriteLine(a);
   break;
    case 2:
        Console.WriteLine(a * Math.Sqrt(2));
        break;
    case 3:
        Console.WriteLine(a / 2);
        break;
    case 4:
        int c = (a / 2);
        Console.WriteLine(a * c /2 );
        break;
}
//14

int a = 2;
switch (a)
{
    case 1:
        Console.WriteLine(a * Math.Sqrt(3 / 6));
        break;
    case 2:
        int R1 = ( a * Math.Sign(3 / 6) );
        Console.WriteLine(2 * R1);
        break;
    case 3:
        Console.WriteLine(Math.Pow(a , 2) * Math.Sqrt( 2 / 4 ));
        break;
}

//15

int M = 4;
int N = 14;
switch (M)
{
    case 1: 
        Console.Write("пики ");
        break;
    case 2:
        Console.Write("трефы ");
        break;
    case 3:
        Console.Write("бубны ");
        break;
    case 4:
        Console.Write("червы ");
        break;
}

switch (N)
{
    case 6:
        Console.WriteLine(6);
        break;
    case 7:
        Console.WriteLine(7);
        break;
    case 8:
        Console.WriteLine(8);
        break;
    case 9:
        Console.WriteLine(9);
        break;
    case 10:
        Console.WriteLine(10);
        break;
    case 11:
        Console.WriteLine(11);
        break;
    case 12:
        Console.WriteLine(12);
        break;
    case 13:
        Console.WriteLine(13);
        break;
    case 14:
        Console.WriteLine(14);
        break;
}

//16

int A = 23;
switch (A)
{
    case 20:
        Console.WriteLine("двадцать лет");
        break;
    case 21:
        Console.WriteLine("двадцать один год");
        break;
    case 22 :
        Console.WriteLine("двадцать два года");
        break;
    case 23:
        Console.WriteLine("двадцать пять лет");
        break;
    case 24:
        Console.WriteLine("тридцать один гоg");
        break;
    case 25:
        Console.WriteLine("тридцать два года");
        break;
    case 26 :
        Console.WriteLine("сорок один год");
        break;
}
//17

int A = 5 ;
switch (A)
{
    case 1 :
        Console.WriteLine("учебное задание");
        break; 
    case 2 : 
    case 3 :
    case 4 :
        Console.WriteLine("учебных задания");
        break;
    case 5 :
    case 20:
        Console.WriteLine("учебных заданий");
        break;
    case 11 :
    case 14 :
        Console.WriteLine("учебных заданий");
        break;
    case 21 :
        Console.WriteLine( "учебное задание");
        break;
    case 22:
    case 23:
    case 24:
        Console.WriteLine("учебных задания");
        break;
    case 25 :
    case 30 :
        Console.WriteLine("учебных заданий");
        break;
    case 31 :
        Console.WriteLine("учебное задание");
        break;
    case 32:
    case 33:
    case 34:
        Console.WriteLine("учебных задания");
        break;
    case 35:
    case 40 :
        Console.WriteLine("учебных заданий");
        break;
    default:
        Console.WriteLine("учебных HET");
        break;
}
//18

int a = 123;
switch (a)
{

    case 100:
        Console.WriteLine("сто");
    break;
    case 101:
        Console.WriteLine("сто один");
        break;
    case 102:
        Console.WriteLine("сто два");
        break;
    case 256:
        Console.WriteLine("двести пятьдесят шесть");
        break;
    case 814 :
        Console.WriteLine(" восемьсот четырнадцать");
        break;
    default:
        Console.WriteLine( "числа ");
        break;
}
//19
int A = 1;
int B = 1;
switch (A)
{
    case 1:
        Console.Write("красной ");
        break;
}

switch (B)
{
    case 1:
        Console.WriteLine("крысы");
        break;
}
//20



int D =19;
int M = 2;
switch (D)
{
    case 20:
        Console.Write("Водолей   ");
        switch (M)
        {
            case 12:
                Console.WriteLine("22.11");
                break;
        }

        break;
    case 19:
        Console.Write("Рыбы    ");
        switch (M)
        {
            case 2:
                Console.WriteLine("19.2");
                break; 
        }
         break;


}*/



