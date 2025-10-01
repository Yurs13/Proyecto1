// See https://aka.ms/new-console-template for more information

using System;
using System.Reflection;

namespace BatallaNaval
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Contadores de victorias para ambos jugadores
            int victoriasJugadorUno = 0;
            int victoriasJugadorDos = 0;

            bool turno = true;
            bool datoCorrecto = false;
            byte continuar = 1;
            bool objetivos = false;
            
            //Este do-while nos permite saber si el programa se ejecutara tras haber finalizado el juego
            do
            {
                //Mostrar el marcador actual al inicio de la partida ---
                Console.Clear(); // Limpiamos la consola antes de empezar la nueva partida
                Console.WriteLine("--- BATALLA NAVAL ---");
                Console.WriteLine($"MARCADOR: Jugador Uno ({victoriasJugadorUno}) | Jugador Dos ({victoriasJugadorDos})");
                Console.WriteLine("---------------------\n");

                //Declaramos la variable que alojara las coordenadas
                string ubicacionBarco;

                //Declaramos ambas matrices
                char[,] playerUno = new char[5, 5];
                char[,] playerDos = new char[5, 5];

                //vamos a declarar el objeto de esta misma clase llamado obtener coordenadas
                Program ubicacion = new Program();

                // FASE DE COLOCACIÓN DE BARCOS (jugador 1)

                //Aqui se aplico una funcion llamada do-while para repetir las coordenadas que ingresen correctamente
                byte[] posicionBarcoUnoJugadorUno; //separamos las coordenadas llamando al metodo obtenerCoordenadas
                do
                {
                    //Primero vamos a solicitar y almacenar las coordenadas para los barcos
                    Console.WriteLine("Jugador uno. Ingresa las coordenadas para el barco uno. Ejemplo: 2,1 ");
                    ubicacionBarco = Console.ReadLine();
                    posicionBarcoUnoJugadorUno = ubicacion.obtenerCoordenadas(ubicacionBarco);
                } while (posicionBarcoUnoJugadorUno == null);

                //Aqui tambien se aplica el do-while para no volver a ingresar la misma coordenada
                byte[] posicionBarcoDosJugadorUno;
                do
                {
                    Console.WriteLine("Jugador uno. ingresa las coordenadas para el barco dos. Ejemplo: 2,1");
                    ubicacionBarco = Console.ReadLine();//reciclamos la variable para no gastar mas espacio
                    posicionBarcoDosJugadorUno = ubicacion.obtenerCoordenadas(ubicacionBarco);

                    //Aqui el jugador uno no debe de ingresar la misma coordenada que el barco 1
                    if (posicionBarcoDosJugadorUno != null && posicionBarcoDosJugadorUno[0] == posicionBarcoUnoJugadorUno[0]
                    && posicionBarcoDosJugadorUno[1] == posicionBarcoUnoJugadorUno[1])
                    {
                        Console.WriteLine("Esta coordenada ya fue ingresada. Intente otra vez ");
                        posicionBarcoDosJugadorUno = null;
                    }
                } while (posicionBarcoDosJugadorUno == null);

                //Eliminamos lo que ingreso el jugador uno 
                Console.Clear();

                // FASE DE COLOCACIÓN DE BARCOS (jugador 2)

                //repetimos el proceso para el jugador dos 
                byte[] posicionBarcoUnoJugadorDos;
                do
                {
                    Console.WriteLine("Jugador dos. Ingresa las coordenadas para el barco uno. Ejemplo: 2,1");
                    ubicacionBarco = Console.ReadLine();
                    posicionBarcoUnoJugadorDos = ubicacion.obtenerCoordenadas(ubicacionBarco);
                } while (posicionBarcoUnoJugadorDos == null);

                //Repetimos el mismo proceso
                byte[] posicionBarcoDosJugadorDos;
                do
                {
                    Console.WriteLine("Jugador dos.Ingresa las coordenadas para el barco dos. Ejemplo: 2,1");
                    ubicacionBarco = Console.ReadLine();
                    posicionBarcoDosJugadorDos = ubicacion.obtenerCoordenadas(ubicacionBarco);

                    // la misma validacion de que no puede ser la misma coordenada 
                    if (posicionBarcoDosJugadorDos != null && posicionBarcoUnoJugadorDos[0] == posicionBarcoDosJugadorDos[0] &&
                    posicionBarcoUnoJugadorDos[1] == posicionBarcoDosJugadorDos[1])
                    {
                        Console.WriteLine("Esta coordenada ya fue ingresada. Intente otra vez");
                        posicionBarcoDosJugadorDos = null;
                    }


                } while (posicionBarcoDosJugadorDos == null);

                //Rellenamos la matriz con los valores correspondientes a las coordenadas de ambos jugadores
                ubicacion.mostrarMapa(posicionBarcoUnoJugadorUno, posicionBarcoDosJugadorUno, playerUno);
                ubicacion.mostrarMapa(posicionBarcoUnoJugadorDos, posicionBarcoDosJugadorDos, playerDos);

                //eliminamos lo que ingreso el jugador 2 
                Console.Clear();

                // CICLO DE JUEGO (Turnos de Ataque)

                do
                {
                    // Cambia el valor de 'turno' (true/false) entre cada jugador.
                    turno = ubicacion.iniciarTurno(turno);
                    switch (turno)
                    {
                        case true: // Turno del Jugador 1
                            Console.WriteLine("Es el turno del jugador uno\n");
                            ubicacion.mostrarMapas(playerUno, playerDos);
                            playerDos = ubicacion.atacarCoordenada(playerDos);
                            if (objetivos = ubicacion.contabilizarBajas(playerDos))
                            {
                                Console.WriteLine("Jugador uno gana!!!\n");
                                // Incrementar contador de Jugador Uno
                                victoriasJugadorUno++;
                            }
                            break;


                        case false: // Turno del Jugador 2
                            Console.WriteLine("Es el turno del jugador dos\n");
                            ubicacion.mostrarMapas(playerUno, playerDos);
                            playerUno = ubicacion.atacarCoordenada(playerUno);
                            if (objetivos = ubicacion.contabilizarBajas(playerUno))
                            {
                                Console.WriteLine("Jugador dos gana!!!\n");
                                // Incrementar contador de Jugador Dos
                                victoriasJugadorDos++;

                            }
                            break;
                    }
                    // El ciclo continúa mientras no se hayan eliminado ambos barcos de un oponente
                } while (objetivos == false);
                
                //Muestra el marcador final de la partida
                Console.WriteLine("\n*** Marcador Actualizado ***");
                Console.WriteLine($"Jugador Uno: {victoriasJugadorUno} | Jugador Dos: {victoriasJugadorDos}");
                Console.WriteLine("****************************");

                //REVANCHA O FIN DE JUEGO

                do
                {
                    Console.WriteLine("\nQuieren revancha? la venganza mata el alma y la envenena\n 1.- Si, quiero venganza\n 2.-No, la venganza es mala");
                    byte respuesta = 0;

                    try
                    {
                        respuesta = byte.Parse(Console.ReadLine());
                        switch (respuesta)
                        {
                            case 1:
                                continuar = 1; // Reinicia el ciclo principal (nueva partida).
                                datoCorrecto = true;
                                break;

                            case 2:
                                continuar = 2; // Finaliza el ciclo principal.
                                datoCorrecto = true;
                                break;

                            default:
                                Console.WriteLine("Ingresa 1 para continuar con la venganza o 2 para huir como gallina");
                                datoCorrecto = false;
                                break;
                        }
                        
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Error en la insercion de la respuesta");
                        datoCorrecto = false;
                    }
                } while (datoCorrecto == false);
                
            } while (continuar == 1);
            Console.WriteLine("\n Adios vaquero!!!\n");

            //Muestra el marcador final del torneo al salir
            Console.WriteLine("--- MARCADOR FINAL DEL TORNEO ---");
            Console.WriteLine($"Jugador Uno: {victoriasJugadorUno} | Jugador Dos: {victoriasJugadorDos}");
            Console.WriteLine("---------------------------------");
        }
        //revisa el arreglo en busqueda de las 2 X, si se encuentran, significa que la partida acabo y se declara un ganador
        public bool contabilizarBajas(char[,] mapa)
        {
            byte bajas = 0;
            // Itera sobre toda la matriz.
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    // Cuenta cada barco hundido ('X').
                    if (mapa[i, j] == 'X')
                    {
                        bajas++;
                    }
                }
            }
            // Retorna True solo si se han hundido los 2 barcos.
            if (bajas == 2)
            {
                return true;
            }
            else {
                return false;
                }
        }

        //metodo que alterna los turnos
        public bool iniciarTurno(bool turno)
        {
            //con esto simplemente vamos a invertir el valor cada vez que se llame el metodo
            if (turno == true)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        //metodo que solicita la insercion de la coordenada de ataque
        public char[,] atacarCoordenada(char[,] mapa)
        {
            byte[] atacarPosicion = null;

            // Pide y valida la coordenada de ataque.
            do
            {
                Console.WriteLine("\nIngresa la coordenada a atacar (Ej: 2,3)");
                string ataque = Console.ReadLine();
                atacarPosicion = obtenerCoordenadas(ataque);
            } while (atacarPosicion == null);

            int fila = atacarPosicion[0] - 1;
            int col = atacarPosicion[1] - 1;

            // Determina el resultado del ataque.
            switch (mapa[fila, col])
            {
                case '-': // Agua (fallo)
                    mapa[fila, col] = '/';
                    Console.Clear();
                    Console.WriteLine("\nAtaque realizado\n");
                    break;
                case 'O': // Barco (acierto)
                    mapa[fila, col] = 'X';
                    Console.Clear();
                    Console.WriteLine("\nObjetivo eliminado\n");
                    break;
                case '/': // Ya atacado (agua)
                case 'X': // Ya atacado (barco)
                    Console.WriteLine("Esta coordenada ya ha sido atacada anteriormente, intenta de nuevo");
                    // Llama a la función recursivamente para volver a pedir coordenadas.
                    atacarCoordenada(mapa);
                    break;
            }

            return mapa;
        }

        //metodo que separa las coordenadas de un string a un arreglo de shorts
        public byte[] obtenerCoordenadas(string coordenadaCompleta)
        {
            byte[] ubicacion = new byte[2];

            try
            {
                // Se utilizara un metodo para  evitar errores al intentar procesar coordenadas que no existen o estan mal formateadas
                if (string.IsNullOrWhiteSpace(coordenadaCompleta))
                {
                    Console.WriteLine("Coordenada invalida. Intenta otra vez.");
                    return null;
                }

                // Divide la cadena por la coma.
                string[] partes = coordenadaCompleta.Split(',');
                if (partes.Length != 2)
                {
                    Console.WriteLine("Coordenada invalida. Ejemplo: 2,1");
                    return null;
                }

                // Parsea las partes a byte y elimina espacios.
                ubicacion[0] = byte.Parse(partes[0].Trim()); // Fila
                ubicacion[1] = byte.Parse(partes[1].Trim()); // Columna

                // Valida que las coordenadas estén en el rango 1 a 5.
                if (ubicacion[0] < 1 || ubicacion[0] > 5 || ubicacion[1] < 1 || ubicacion[1] > 5)
                {
                    Console.WriteLine("Esta fuera del rango. Debe ser entre 1 y 5.");
                    return null;
                }
                return ubicacion;
            }
            catch (FormatException)
            {
                Console.WriteLine("Coordenada invalida. Debe ingresar numeros validos.");
                return null;
            }
        }

        //metodo que llena los mapas iniciales y los muestra en consola
        public void mostrarMapa(byte[] posicionBarcoUno, byte[] posicionBarcoDos, char[,] mapa)
        {
            Console.WriteLine("  1 2 3 4 5");
            // Inicializa las celdas con 'O' para el barco o '-' para agua.
            for (int i = 0; i < 5; i++)
            {

                for (int j = 0; j < 5; j++)
                {
                    //aqui se rellena la matriz con los 2 barcos del jugador, asignando un valor para cada caso 
                    // O = ubicacion del barco. - = ubicacion vacia no atacada
                    if ((i == posicionBarcoUno[0] - 1 && j == posicionBarcoUno[1] - 1) ||
                        (i == posicionBarcoDos[0] - 1 && j == posicionBarcoDos[1] - 1))
                    {
                        mapa[i, j] = 'O'; // Posición de barco
                    }
                    else
                    {
                        mapa[i, j] = '-'; // Posición de agua
                    }
                }
            }
        }

        //metodo que muestra las 2 matrices sin revelar la posicion (asistente visual)
        public void mostrarMapas(char[,] mapaJugadorUno, char[,] mapaJugadorDos)
        {
            // encabezados
            Console.WriteLine("Jugador uno             Jugador dos");
            Console.WriteLine("  1 2 3 4 5             1 2 3 4 5");

            for (int i = 0; i < 5; i++)
            {
                // índice fila jugador 1
                Console.Write((i + 1) + " ");

                // imprimimos el mapa del jugador 1
                for (int j = 0; j < 5; j++)
                {
                    char simbolo;
                    if (mapaJugadorUno[i, j] == 'O')
                    {
                        simbolo = '-';
                    }
                    else
                    {
                        simbolo = mapaJugadorUno[i, j];
                    }
                    Console.Write(simbolo + " ");
                }
                //agregamos este espacio para que coincidan las columnas
                Console.Write("          ");

                // numero de fila para el jugador 2
                Console.Write((i + 1) + " ");

                // mapa del jugador 2
                for (int k = 0; k < 5; k++)
                {
                    char simbolo;
                    if (mapaJugadorDos[i, k] == 'O')
                    {
                        simbolo = '-'; // El enemigo solo ve agua no atacada.
                    }
                    else
                    {
                        simbolo = mapaJugadorDos[i, k]; // El enemigo ve sus aciertos (X) o fallos (/).
                    }
                    Console.Write(simbolo + " ");
                }

                Console.WriteLine();
            }
        }


    }
}
