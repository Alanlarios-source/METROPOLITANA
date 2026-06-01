using System;

namespace EjemploStruct{


    class Program{
        static void Main(string[] args){
            int pinCorrecto = 1234;
            int saldo = 1500;

            Console.WriteLine("Ingresa tu PIN.");
            int pinIngresado = int.Parse(Console.ReadLine());

            if(pinIngresado != pinCorrecto){
                Console.WriteLine("PIN incorrecto. Acceso denegado.");
                return;
            }//fin if

            int opcion;
            // Despliegue del menú principal.
            do{
                Console.WriteLine("\n ====== CAJERO AUTOMÁTICO ======");
                Console.WriteLine
           