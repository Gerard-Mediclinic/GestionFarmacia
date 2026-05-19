using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Net.Security;
using System.Linq.Expressions;

namespace InventarioFarmacia
{
    internal class Program
    {
      public  struct medicamento // struct de medicamentos
        {
            public string marca;
            public string tipo;
            public double precio;
            public string fechaV;
            public int cantidad;
        }
      public  struct Usuario // struct de usuarios
        {
            public string user;
            public string contraseña;
            public int tipo;
        }

        public static string valido(string a) // funcion para validar si el string no esta vacio
        {

            while (string.IsNullOrEmpty(a))
            {

                Console.WriteLine("Campo vacio, Escriba una opcion valida");
                Console.Write("\t        :");
                a = Console.ReadLine();
                Console.Write("\n");

            }
            return a;
        }

        public static Usuario[] NuevoUsuario(Usuario[] newuser)
        {
            string usuario,contra;
            int tipo;
            Console.Clear();
            Console.WriteLine("\n\t AGREGAR USUARIO ");

            Console.WriteLine("\n\t ingrese el nombre del usuario ");
            Console.Write("\n");
            Console.Write("\t      USUARIO :  ");
            usuario = Console.ReadLine();
            usuario = valido(usuario);
            


            Console.WriteLine("\n\t ingrese la contraseña ");
            Console.Write("\n");
            Console.Write("\t contraseña :  ");
            contra = Console.ReadLine();
          

            Console.WriteLine("\n\t ingrese el numero del tipo de usuario ");
            Console.WriteLine("\t1. admin");
            Console.WriteLine("\t2. gerente");
            Console.WriteLine("\t3. bodega");
            Console.Write("\n");
            Console.Write("\t Tipo :  ");
            tipo = int.Parse(Console.ReadLine());

            for (int i = 0; i < 10; i++)
            {
                if (newuser[i].user != null)
                {
                    newuser[i].user = usuario;
                    newuser[i].contraseña = contra;
                    newuser[i].tipo = tipo;
                }
            }
            Console.WriteLine("\n\t -----Usuario "+ usuario + "  Ingresado Exitosamente presione una tecla para continuar");
            Console.ReadKey();

            return newuser;
        }




       public static void AdminMenu(Usuario[] userArr) // menu para usuario admin
        {
           bool op1 = false;
           bool inv1 = false;
            int op2 = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("\n\t Farmacias Despertad sistema de inventario ");
                Console.WriteLine("\n\t selecciones una opcion ");
                Console.WriteLine("\t1. Mostrar inventario");
                Console.WriteLine("\t2. Agregar Medicamento");
                Console.WriteLine("\t3. Eliminar Medicamento");
                Console.WriteLine("\t4. Buscar Medicamento");
                Console.WriteLine("\t5. Agregar Usuario");
                Console.WriteLine("\t6.  Cambiar usuario");
                Console.WriteLine("\t7. Cerrar Programa");
                //NuevoUsuario(userArr)

                op2 = int.Parse(Console.ReadLine());
                string op3 = op2.ToString();
                op3 = valido(op3);
                op2 = int.Parse(op3);

                switch (op2)
                {
                    case 1:
                       // MostrarInventario();
                        break;
                    case 2:
                        //AgregarMedicamento();
                        break;
                    case 3:
                        //EliminarMedicamento();
                        break;
                    case 4:
                        //BuscarInventario();
                        break;
                    case 5:
                        userArr = NuevoUsuario(userArr);
                        break;
                    case 6:
                        Console.WriteLine("\n\t Cambiando de usuario");
                        inv1 = true;
                        Console.ReadKey();
                        break;
                    case 7:
                        op1 = true;
                        inv1 = true;
                        break;
                    default:
                        Console.WriteLine("\n\t opcion no valida ");
                        break;

                }
            } while (!inv1);

        }

        static void Main(string[] args)
        {
            
            // configuracion de consola
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.White;
            Console.Title = " Farmacias Despertad sistema de inventario ";
            Console.Clear();

            // Decaracion de variables
            string user, contraseña, op3; // usuarios y contraseña  
            bool op1 = false; // bool para menu de usuarios 
            bool inv1 = false; // bool para menu de inventario 
            int op2 ; // opcion para menu fase 2
            int cantidadMedicamento = 0;// contador para la cantidad de medicamento existente

            medicamento[] medicamentosArr = new medicamento[30]; // arreglo de todos los medicamentos  
            string[] ubicacionMed = new string[30]; // arreglo para ubicaciones
            int[] Medicamentos = new int[30]; // arreglo para los medicamentos eliminados
             // variables de arreglos para inicio de secion
            Usuario[] userArr = new Usuario[10];

            //inicializacion de variables iniciales
            userArr[0].user = "admin";
            userArr[0].contraseña = "123";
            userArr[0].tipo = 1;

            userArr[1].user = "Gerente";
            userArr[1].contraseña = "123";
            userArr[1].tipo = 2;

            userArr[2].user = "bodeguero";
            userArr[2].contraseña = "123";
            userArr[2].tipo = 3;

            int cantuser = 3;

            for (int i = 0; i > 30; i++)
            {
                Medicamentos[i] = 0;  
            }


            // funcion para mostrar inventario
            void BuscarInventario()
            {
                if (cantidadMedicamento > 0)
                {
                    Console.Clear();
                    Console.WriteLine("\n\t Busqueda de medicamentos ");
                    Console.WriteLine("\n\t selecccione un metodo de busqueda ");
                    Console.WriteLine("\t1. Buscar Marca");
                    Console.WriteLine("\t2. Buscar  por tipo");
                    Console.WriteLine("\t3. Buscar  por precio");
                    Console.WriteLine("\t4. Buscar  por cantidad");

                    int op;
                   
                    op = int.Parse(Console.ReadLine());
             

                    switch (op)
                    {
                        case 1:
                            string marc;
                            Console.WriteLine("\t ingrese la marca del medicamento");
                            marc = Console.ReadLine();
                            for (int i = 0; i < cantidadMedicamento; i++)
                            {
                                if (medicamentosArr[i].marca == marc)
                                {
                                    Console.WriteLine("\n\t Medicamento con id : " + (i + 1) + " ");
                                    Console.WriteLine("\n\t Marca del medicamento = " + medicamentosArr[i].marca + " ");
                                    Console.WriteLine("\n\t Tipo del medicamento = " + medicamentosArr[i].tipo + " ");
                                    Console.WriteLine("\n\t Precio del medicamento = " + medicamentosArr[i].precio + " ");
                                    Console.WriteLine("\n\t Fecha de vencimiento del medicamento = " + medicamentosArr[i].fechaV + " ");
                                    Console.WriteLine("\n\t Cantidad = " + medicamentosArr[i].cantidad + " ");
                                    Console.WriteLine("\n\t ubicacion = " + ubicacionMed[i] + " ");
                                    Console.Write("\n -------------------------------------------");
                                }
                                
                            }
                            Console.ReadKey();
                            break;
                        case 2:
                            string tip;
                            Console.WriteLine("\t ingrese el tipo del medicamento");
                            tip = Console.ReadLine();
                            for (int i = 0; i < cantidadMedicamento; i++)
                            {
                                if (medicamentosArr[i].tipo == tip)
                                {
                                    Console.WriteLine("\n\t Medicamento con id : " + (i + 1) + " ");
                                    Console.WriteLine("\n\t Marca del medicamento = " + medicamentosArr[i].marca + " ");
                                    Console.WriteLine("\n\t Tipo del medicamento = " + medicamentosArr[i].tipo + " ");
                                    Console.WriteLine("\n\t Precio del medicamento = " + medicamentosArr[i].precio + " ");
                                    Console.WriteLine("\n\t Fecha de vencimiento del medicamento = " + medicamentosArr[i].fechaV + " ");
                                    Console.WriteLine("\n\t Cantidad = " + medicamentosArr[i].cantidad + " ");
                                    Console.WriteLine("\n\t ubicacion = " + ubicacionMed[i] + " ");
                                    Console.Write("\n -------------------------------------------");
                                }
                            }
                            Console.ReadKey();
                            break;
                        case 3:
                            double prec;
                            Console.WriteLine("\t ingrese el precio del medicamento");
                            prec = Double.Parse(Console.ReadLine());
                            for (int i = 0; i < cantidadMedicamento; i++)
                            {
                                if (medicamentosArr[i].precio == prec)
                                {
                                    Console.WriteLine("\n\t Medicamento con id : " + (i + 1) + " ");
                                    Console.WriteLine("\n\t Marca del medicamento = " + medicamentosArr[i].marca + " ");
                                    Console.WriteLine("\n\t Tipo del medicamento = " + medicamentosArr[i].tipo + " ");
                                    Console.WriteLine("\n\t Precio del medicamento = " + medicamentosArr[i].precio + " ");
                                    Console.WriteLine("\n\t Fecha de vencimiento del medicamento = " + medicamentosArr[i].fechaV + " ");
                                    Console.WriteLine("\n\t Cantidad = " + medicamentosArr[i].cantidad + " ");
                                    Console.WriteLine("\n\t ubicacion = " + ubicacionMed[i] + " ");
                                    Console.Write("\n -------------------------------------------");
                                }
                            }
                            Console.ReadKey();
                            break;
                        case 4:
                            double can;
                            Console.WriteLine("\t ingrese la cantidad del medicamento");
                            can = int.Parse(Console.ReadLine());
                            for (int i = 0; i < cantidadMedicamento; i++)
                            {
                                if (medicamentosArr[i].cantidad == can)
                                {
                                    Console.WriteLine("\n\t Medicamento con id : " + (i + 1) + " ");
                                    Console.WriteLine("\n\t Marca del medicamento = " + medicamentosArr[i].marca + " ");
                                    Console.WriteLine("\n\t Tipo del medicamento = " + medicamentosArr[i].tipo + " ");
                                    Console.WriteLine("\n\t Precio del medicamento = " + medicamentosArr[i].precio + " ");
                                    Console.WriteLine("\n\t Fecha de vencimiento del medicamento = " + medicamentosArr[i].fechaV + " ");
                                    Console.WriteLine("\n\t Cantidad = " + medicamentosArr[i].cantidad + " ");
                                    Console.WriteLine("\n\t ubicacion = " + ubicacionMed[i] + " ");
                                    Console.Write("\n -------------------------------------------");
                                }
                            }
                            Console.ReadKey();
                            break;
         
                        default:
                            Console.WriteLine("\n\t opcion no valida ");
                            Console.ReadKey();
                            break;

                    }
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("\n\t Inventario vacio");
                    Console.ReadKey();
                }

            }
            // funcion para agregar medicamento al inventario
            void AgregarMedicamento()
            {
                int pos = 0; ; // variable de la primera posicion disponible
                for (int i = 0; i < 30; i++)
                {
                    if(Medicamentos[i] == 0)
                    {
                        pos = i;
                        Medicamentos[i] = 1;
                        break;
                    }
                }
             
                Console.Clear();
                Console.WriteLine("\n\t Agregando Medicamento al inventario por favor ingrese los siguientes campos");
                Console.WriteLine("\t  marca ");
                medicamentosArr[pos].marca = Console.ReadLine();
                Console.WriteLine("\t  tipo ");
                medicamentosArr[pos].tipo = Console.ReadLine();

                Console.WriteLine("\t  precio ");
                medicamentosArr[pos].precio = double.Parse(Console.ReadLine());

                Console.WriteLine("\t  fecha de vencimiento ");
                medicamentosArr[pos].fechaV = Console.ReadLine();

                Console.WriteLine("\t  cantidad ");
                medicamentosArr[pos].cantidad = int.Parse(Console.ReadLine());

                Console.WriteLine("\t  ubicacion ");
                ubicacionMed[pos] = Console.ReadLine(); 


                Console.Write("\n");
                cantidadMedicamento++;
                




            }
            // funcion para  eliminar medicamento del inventario
            void EliminarMedicamento()
            {
                if (cantidadMedicamento > 0)
                {
                    Console.Clear();
                    Console.WriteLine("\n\t Eliminar Medicamento ");
                    Console.WriteLine("\n\t EScriba el ID del medicamento a Eliminar ");
                    int i = int.Parse(Console.ReadLine());
                    i = i - 1;
              
                            Console.WriteLine("\n\t Medicamento con id : " + (i + 1) + " ");
                            Console.WriteLine("\n\t Marca del medicamento = " + medicamentosArr[i].marca + " ");
                            Console.WriteLine("\n\t Tipo del medicamento = " + medicamentosArr[i].tipo + " ");
                            Console.WriteLine("\n\t Precio del medicamento = " + medicamentosArr[i].precio + " ");
                            Console.WriteLine("\n\t Fecha de vencimiento del medicamento = " + medicamentosArr[i].fechaV + " ");
                            Console.WriteLine("\n\t Cantidad = " + medicamentosArr[i].cantidad + " ");
                            Console.WriteLine("\n\t ubicacion = " + ubicacionMed[i] + " ");

                    Console.WriteLine("\n\tEste medicamento sera eliminado ");
                    Medicamentos[i] = 0;
                    cantidadMedicamento--;

                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("\n\t Inventario vacio");
                }
                Console.ReadKey();
            }
            // funcion para  eliminar medicamento del inventario
            void MostrarInventario()
            {
                if (cantidadMedicamento > 0)
                {
                    
                    for (int i = 0; i < 30; i++)
                    {
                        if (Medicamentos[i]==1)
                        {
                            Console.WriteLine("\n\t Medicamento con id : " + (i + 1) + " ");
                            Console.WriteLine("\n\t Marca del medicamento = " + medicamentosArr[i].marca + " ");
                            Console.WriteLine("\n\t Tipo del medicamento = " + medicamentosArr[i].tipo + " ");
                            Console.WriteLine("\n\t Precio del medicamento = " + medicamentosArr[i].precio + " ");
                            Console.WriteLine("\n\t Fecha de vencimiento del medicamento = " + medicamentosArr[i].fechaV + " ");
                            Console.WriteLine("\n\t Cantidad = " + medicamentosArr[i].cantidad + " ");
                            Console.WriteLine("\n\t ubicacion = " + ubicacionMed[i] + " ");
                            Console.Write("\n -------------------------------------------");
                            Console.ReadKey();
                        }
                     
                    }
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("\n\t Inventario vacio");
                }
                Console.ReadKey();
            }

           

            void userMenu() // menu para usuario general
            {
                op1 = false;
                inv1 = false;
                do
                {
                    Console.Clear();
                    Console.WriteLine("\n\t Farmacias Despertad sistema de inventario ");
                    Console.WriteLine("\n\t selecciones una opcion ");
                    Console.WriteLine("\t1. Mostrar inventario");
                    Console.WriteLine("\t2. Buscar Medicamento");
                    Console.WriteLine("\t3. Cambiar usuario");
                    Console.WriteLine("\t4. Cerrar programa");

                    op2 = int.Parse(Console.ReadLine());
                    op3 = op2.ToString();
                    op3 = valido(op3);
                    op2 = int.Parse(op3);

                    switch (op2)
                    {
                        case 1:
                            MostrarInventario();
                            break;
                        case 2:
                            BuscarInventario();
                            break;
                        case 3:
                            Console.WriteLine("\n\t Cambiando de usuario");
                            inv1 = true;
                            Console.ReadKey();
                            break;
                        case 4:
                            op1 = true;
                            inv1 = true;
                            break;
                        default:
                            Console.WriteLine("\n\t opcion no valida ");
                            break;

                    }
                } while (!inv1);
            }

            void ManagerMenu() // menu para usuario manager
            {
                op1 = false;
                inv1 = false;
                do
                {
                    Console.Clear();
                    Console.WriteLine("\n\t Farmacias Despertad sistema de inventario ");
                    Console.WriteLine("\n\t selecciones una opcion ");
                    Console.WriteLine("\t1. Mostrar inventario");
                    Console.WriteLine("\t2. Agregar Medicamento");
                    Console.WriteLine("\t3. Buscar inventario");
                    Console.WriteLine("\t4. Cambiar usuario");
                    Console.WriteLine("\t5. Cerrar programa");

                    op2 = int.Parse(Console.ReadLine());
                    op3 = op2.ToString();
                    op3 = valido(op3);
                    op2 = int.Parse(op3);

                    switch (op2)
                    {
                        case 1:
                            MostrarInventario();
                            break;
                        case 2:
                            AgregarMedicamento();
                            break;
                        case 3:
                            AgregarMedicamento();
                            break;

                        case 4:
                            Console.WriteLine("\n\t Cambiando de usuario");
                            inv1 = true;
                            Console.ReadKey();
                            break;
                        case 5:
                            op1 = true;
                            inv1 = true;
                            break;
                        default:
                            Console.WriteLine("\n\t opcion no valida ");
                            break;

                    }
                } while (!inv1);
            }

            Console.Clear();
            Console.WriteLine("\n\t ****** Farmacia Despertad ******");
            Console.Write("\n");
            Console.WriteLine("\t  BIENVENIDO AL SISTEMA DE INVENTARIO");

            Console.ReadKey();


            // seleccion de menu dependiendo del ususario
            do
            {

                bool usuarioCorrecto = false;

                do
                {
                Console.Clear();
                Console.WriteLine("\n\t ****** Farmacia Despertad ******");
                Console.Write("\n");
                Console.Write("\t      USUARIO :  ");
                user = Console.ReadLine();
                user = valido(user);
                Console.Write("\n");
                Console.Write("\t      CONTRASEÑA :  ");
                contraseña = Console.ReadLine();
                contraseña = valido(contraseña);
                Console.ReadKey();
             
               
                    for (int i = 0; i < 10; i++)
                    {
                        if (userArr[i].user == user && userArr[i].contraseña == contraseña)
                        {
                            switch (userArr[i].tipo)
                            {
                                case 1:
                                    {
                                        AdminMenu(userArr);
                                        usuarioCorrecto = true;
                                    }
                                    break;
                                case 2:
                                    {
                                        ManagerMenu();
                                        usuarioCorrecto = true;
                                    }
                                    break;
                                default:
                                    {
                                        userMenu();
                                        usuarioCorrecto = true;
                                    }
                                    break;

                            }

                        }

                    }




                } while (!usuarioCorrecto);



            } while (op1 == false);

            Console.WriteLine("\n\t programa finalizando ");
            Console.ReadKey();


        }
    }

}
