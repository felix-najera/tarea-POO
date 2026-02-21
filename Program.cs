
//ejercicios de los videos 

string nombre = "felix";
int edad = 19;
bool activo = false;
DateTime fecha = DateTime.Now;
float precio = 1.500f;
decimal descuento = 10.50m;

Console.WriteLine(nombre);
Console.WriteLine(edad);
Console.WriteLine(fecha);
Console.WriteLine(activo);  
Console.WriteLine(descuento);
Console.ReadKey();

string nombre = "ana";
int edad = 25;

Console.WriteLine("hola bienvenida: " + nombre +"\n"+
"Edad: " +  edad);

Console.WriteLine($"hola bienvenida: {nombre} Edad: {edad +5}");

//constantes
const double PI = 3.1416;

//video 9

int valor = 200;
int total = valor;
Console.WriteLine(total);
//casting explicito

double precio = 500.788;
int descuento = (int)precio;
Console.WriteLine(descuento);

string palabra = "85255";
int numero = Convert.ToInt32(palabra);
Console.WriteLine(numero);

string textoDecimal = "558.85";
double value = double.Parse(textoDecimal);


//valores aritmeticos
int valor1 = 25, valor2= 85, valor3=45;
int total = valor1 + valor2;
Console.WriteLine("la suma es: "+ total);

//resta 
int resta = valor1 - valor2;
Console.WriteLine("la resta es: " + resta);

//multipi
int multi = valor3 * valor2;
Console.WriteLine("la multiplicacion es: " + multi);

//division
int division = valor3 / valor2;
Console.WriteLine("la division es: " + division);

//mod
int mod = valor2 % valor1;
Console.WriteLine("el residuo es: " + mod);
Console.ReadKey();