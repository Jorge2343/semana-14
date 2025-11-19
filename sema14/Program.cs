using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sema14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int op;
            string cadena1 = null;
            string cadena2 = null;
            do
            {
                Console.WriteLine("#### Menu Arreglo Cadenas ####");
                Console.WriteLine("1. Registrar Mensaje");
                Console.WriteLine("2. Mostrar Arreglo");
                Console.WriteLine("3. Mostrar Longitud");
                Console.WriteLine("4. Mostrar Mayusculas / Minusculas");
                Console.WriteLine("5. Extraer Subcadena");
                Console.WriteLine("6. Empieza con");
                Console.WriteLine("7. Continue");
                Console.WriteLine("8. Termine con");
                Console.WriteLine("9. Comparar  Cadenas");
                Console.WriteLine("10. Comparar cadenas (compare)");
                Console.WriteLine("11. Eliminar Espacio");
                Console.WriteLine("12. Ordenar Carateres");
                Console.WriteLine("13. Mostrar codigo ASCII");
                Console.WriteLine("Select Option: ");
                op= int.Parse(Console.ReadLine());
                Console.Clear();
                switch(op)
                {
                    case 1: Console.WriteLine("Ingrese un mensaje");
                        cadena1 = Console.ReadLine();
                        break;
                    case 2: Console.WriteLine("Mostrar Arreglo");
                        mostrar_arreglo(cadena1);
                        break;
                    case 3: Console.WriteLine("Mostrar Longitud");
                        mostrar_longitud(cadena1);
                        break;
                    case 4:
                        cambiar_mayusculas_minusculas(cadena1); 
                        break;
                    case 5:extraer_subcadena(cadena1, 2, 9);
                        break;
                    case 6: 
                        Console.WriteLine("Ingrese texto con que inicia el mensaje");
                        string texto = Console.ReadLine();
                        Empiezacon(cadena1, texto);
                        break;
                    case 7:
                        Console.WriteLine("Ingrese texto con que contiene el mensaje");
                        string texto2 = Console.ReadLine();
                        Contienecon(cadena1, texto2);
                        break;
                    case 8:
                        Console.WriteLine("Ingrese texto con que termina el mensaje");
                        string texto3 = Console.ReadLine();
                        Terminacon(cadena1, texto3);
                        break;
                     case 9:
                        Console.WriteLine("Ingrese otro mensaje");
                        cadena2 = Console.ReadLine();
                        compararEquals(cadena1, cadena2);
                        break;
                     case 10:
                        Compararcompare(cadena1, cadena2);
                        break;
                     case 11:
                        eliminarespacio(cadena1);
                        break;
                     case 12:
                        ordenar_caracteres(cadena1);
                        break;
                     case 13: Console.WriteLine("Codigo ASCII");
                        ascii();
                        break;
                     case 0: Console.WriteLine(" ....Saliendo....");
                        break;
                     default: Console.WriteLine("Opcion Incorrecta");
                       break;
                }
                Console.ReadKey();
                Console.Clear();

            }
            while (op!=0);
        }
        //case2
        static void mostrar_arreglo(string arreglo)
        {
            for (int i = 0; i < arreglo.Length; i++)
            {
                Console.WriteLine($"Cad[{i}]: {arreglo[i]}");
            }
        }
        //case 3
        static void mostrar_longitud(string arreglo)
        {
            Console.WriteLine($"Tiene{arreglo.Length} caracteres");
        }
        //case 4
       static void cambiar_mayusculas_minusculas(string arreglo)
       {
            Console.WriteLine($"En Mayusculas: {arreglo.ToUpper()}");
            Console.WriteLine($"En Minusculas: {arreglo.ToLower()}");
       }
        //case 5
        static void extraer_subcadena(string arreglo, int inicio, int longitud)
        {
            if (inicio + longitud <= arreglo.Length)
            {
                string subcadena = arreglo.Substring(inicio + longitud);
                Console.WriteLine($"subcadena desde{inicio} hasta {longitud}: subcadena es {subcadena}");
            }
            else
            {
                Console.WriteLine("Los parametros exceden la loongitud de la cadena");
            }
        }
        //case 6
        static bool Empiezacon(string arreglo,string texto) 
        {
            bool resultado = arreglo.StartsWith(texto);
            //startsWith (inicio)
            Console.WriteLine($"{arreglo} empieza con {texto}? {resultado}");
            return resultado;
        }
        //case 7
        static bool Contienecon(string arreglo,string texto)
        {
            bool resultado = arreglo.Contains(texto);
            //Contains (intermedio)
            Console.WriteLine($"{arreglo} contiene con {texto}? {resultado}");
            return resultado;
        }
        //case 8
        static bool Terminacon(string arreglo,string texto)
        {
            bool resultado = arreglo.EndsWith(texto);
            //EndsWith (final)
            Console.WriteLine($"{arreglo} termina con {texto}? {resultado}");
            return resultado;
        }
        //case 9
        static void compararEquals(string arreglo1, string arreglo2)
        {
            bool soniguales = arreglo1.Equals(arreglo2, StringComparison.OrdinalIgnoreCase);
            Console.WriteLine($"{arreglo1} es igual que {arreglo2}? {soniguales} (Ignorando Mayusculas)");
        }
        //case 10
        static void Compararcompare(string arreglo1, string arreglo2)
        {
            int comparacion = string.Compare(arreglo1, arreglo2, StringComparison.OrdinalIgnoreCase);
            string resultado = comparacion == 0 ? "Son iguales" :
            comparacion < 0 ? $"Viene antes que{arreglo2}" :
            $"Viene despues de {arreglo2}";
            Console.WriteLine($"{arreglo1} {resultado}");
        }
        //case 11
        static string eliminarespacio(string arreglo) 
        {
            string limpia = arreglo.Trim();
            Console.WriteLine($"Original: {arreglo} -->Limpio: {limpia}");
            return limpia;
        }
        //case 12
        static String ordenar_caracteres(string arreglo)
        {
            char[] cadena = arreglo.ToCharArray();
            Array.Sort(cadena);
            string ordenada = new string(cadena);
            Console.WriteLine($"Cadena ordenada: {ordenada}");
            return ordenada;
        }
        //case 13
        static void ascii()
        {
            for (int i = 1; i <= 255; i++)
            {
                Console.WriteLine($"{i} {(char)i} {"/t"}");  
            }
        }
    }    
}
