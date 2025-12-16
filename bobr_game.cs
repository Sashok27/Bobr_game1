using System;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices.Marshalling;
using System.Threading;


namespace sravnenie
{
    class bobr_game
    {
        
    static void Win(ref short force, ref bool flag)
        {
            Console.BackgroundColor = ConsoleColor.Green;
            if (force > 150)
            {
                Console.WriteLine($"Победа! Вы стали настоящим гигачадом, ваша сила: {force}\nВы настолько сильны, что вам больше нечего делать на этом ничтожном ручье.");
                Console.WriteLine($"Нажмите любую клавишу, чтобы погрузиться в GYM до конца жизни....");
                Console.ReadKey();
                flag = false;
            }

            Console.ResetColor();
            
        }   
    static void Die(ref short hp, ref short force, ref short vesele, ref bool flag)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            if (hp < 0)
            {   
                Console.WriteLine($"К сожалению, показатель здоровья упал ниже нуля: {hp}\nВы погибли как настоящий бобр\nБревно вам будет пухом...");
                Console.WriteLine($"Нажмите любую клавишу, чтобы покинуть этот мир....");
                Console.ReadKey();
                flag = false;
                
            } else if (force < 0)
            {   
                Console.WriteLine($"К сожалению, показатель силы упал ниже нуля: {force}\nВаши руки стали как соломинки\nЗа такую ничтожность вас выгоняют из общества бобров...");
                Console.WriteLine($"Нажмите любую клавишу, чтобы начать скитаться в этом бескрайнем мире....");
                Console.ReadKey();
                flag = false;
                
            } 
            else if (vesele < 0)
            {   
                Console.WriteLine($"К сожалению, показатель веселья упал ниже нуля: {vesele}\nВас наполняет грусть и отчаяние, жизнь бобра плоха без веселья\nВам не остается никакого выхода, как до конца жизни \nсмотреть короткие ролики в интернете в надежде найти веселье...");
                Console.WriteLine($"Нажмите любую клавишу, чтобы начать смотреть ролики в интернете до конца жизни....");
                Console.ReadKey();
                flag = false;
                
            } 

            Console.ResetColor();
            
        }

        static char Menu(ref short hp, ref short force, ref short vesele, ref bool flag)
        {   
            Die(ref  hp, ref  force, ref  vesele, ref  flag);
            Win(ref  force, ref  flag);
            Console.Clear();
            Console.WriteLine("\n     --меню--");
            Console.Write("\n1) Ваши характеристики\n2) Тренироваться (тягать бревна)\n3) Исследовать лес\n4) Библиотека\n\nВведите цифру: "); 
            char choice = Convert.ToChar(Console.ReadLine());
            return choice;
        }




        static short Trenerovka(short force)
        {
            sbyte num1, num2, res;
            byte iteraci = 0;
            char znak;
            char[] plus_minus = new char[2];
        

            Random random = new Random();
            
            
            while(iteraci < 3)
            {

                plus_minus[0] = '+'; plus_minus[1] = '-';
                num1 = Convert.ToSByte(random.Next(1,51));  num2 = Convert.ToSByte(random.Next(1,51));
                znak = plus_minus[Convert.ToByte(random.Next(0,2))];
                Console.Write($"{num1} {znak} {num2} =  "); res = Convert.ToSByte(Console.ReadLine());

            
            switch (znak)
            {
                case '+':
                    if (num1 + num2 == res)
                    {
                        Console.WriteLine($"\nПравильно! +1 cилушка");
                        ++force;
                        ++iteraci;
                    }
                    else {
                        Console.WriteLine($"\nНЕправильно!");
                        ++iteraci;
                    }
                break;

                case '-':
                    if (num1 - num2 == res)
                        {
                            Console.WriteLine($"\nПравильно! +1 cилушка");
                            ++force;
                            ++iteraci;
                        }
                        else {
                            Console.WriteLine($"\nНЕправильно!");
                            ++iteraci;
                        }

                break;

                default: ++iteraci;
                break;
            }
            
            }
            
            return force;

        }

        static short Luli(short hp, short force,byte damage, string her)
        {
            Console.ForegroundColor = ConsoleColor.Red; 
            
            Console.WriteLine($"\nВы бьете {her}, но получаете люлей\nСила врага: {damage}\nВаша сила: {force}");
            Console.ResetColor();
            if ( Math.Abs(force - damage) > 30)
            {
                
                return Convert.ToInt16(hp - (Convert.ToInt16(Math.Abs(force - damage)/2)) );
            }

            else
            {
               return Convert.ToInt16(hp - (Convert.ToInt16(Math.Abs(force - damage))) );
            }
             
             
        }

        static void Forest(ref short hp, ref short force, ref short vesele)
        {
            Random random = new Random();
            string[,] heroes =  new string[3,2];
            string her;
            heroes[0,0] = "Красная жаба"; heroes[0,1] = "Зеленая жаба";
            heroes[1,0] = "Красный жирный снегирь"; heroes[1,1] = "Зеленый жирный снегирь";
            heroes[2,0] = "Красный пушистый кот"; heroes[2,1] = "Зеленый пушистый кот";
            her = heroes[random.Next(0,3), random.Next(0,2)];

            Console.WriteLine($"Вам встретился {her}");
            Console.Write($"\nЧто вы сделаете?\n1)Ударить\n2)Погладить\n3)Пошутить\n\nВведите цифру: "); char answer = Convert.ToChar(Console.ReadLine());


            short f_hp = hp, f_force = force, f_vesele = vesele;
            switch (answer)
            {
                case '1':
                    byte damage = Convert.ToByte(random.Next(1,86));
                    

                    switch (her)
                    {
                        case "Красная жаба":
                        if (force > damage)
                            {   
                                Console.WriteLine($"\nСила врага: {damage}\nВаша сила: {force}");
                                Console.ForegroundColor = ConsoleColor.Green; 
                                Console.WriteLine($"\nВы бьете {her}, Жаба надувается и лопается, из нее выпадают гантели");
                                force += 20;
                                Console.ResetColor();
                                
                            }
                        else if(force < damage)
                            {
                                hp = Luli(hp, force, damage, her);
                            }
                        else Console.WriteLine("Ваши силы равны, вы расходитесь мирно...");
                        break;


                        case "Зеленая жаба":
                        if (force > damage)
                            {
                                Console.WriteLine($"\nСила врага: {damage}\nВаша сила: {force}");
                                Console.ForegroundColor = ConsoleColor.Green; 
                                Console.WriteLine($"\nВы бьете {her}, она начинает громко плакать...\nВам стыдно за свой поступок\nЖаба отдает вам золотой ножик");
                                force += 25;
                                vesele -= 3;
                                Console.ResetColor();
                                
                            }
                        else if(force < damage)
                            {
                                hp = Luli(hp, force, damage, her);
                            }

                        else Console.WriteLine("Ваши силы равны, вы расходитесь мирно...");
                        break;



                        case "Красный жирный снегирь":
                        if (force > damage)
                            {
                                Console.WriteLine($"\nСила врага: {damage}\nВаша сила: {force}");
                                Console.ForegroundColor = ConsoleColor.Green; 
                                Console.WriteLine($"\nВы бьете {her}, из клюва выпадает полезная рябина");
                                hp += 20;
                                force -= 15;
                                Console.ResetColor();
                                
                            }
                        else if(force < damage)
                            {
                                hp = Luli(hp, force, damage, her);
                            }

                        else Console.WriteLine("Ваши силы равны, вы расходитесь мирно...");
                        
                        break;


                        case "Зеленый жирный снегирь":
                        if (force > damage)
                            {
                                Console.WriteLine($"\nСила врага: {damage}\nВаша сила: {force}");
                                Console.ForegroundColor = ConsoleColor.Green; 
                                Console.WriteLine($"\nВы бьете {her}, стреляет в вас ядовитым плевком, но выпадает стальное перо");
                                hp -= 5;
                                force += 10;
                                Console.ResetColor();
                                
                            }
                        else if(force < damage)
                            {
                                hp = Luli(hp, force, damage, her);
                            }

                        else Console.WriteLine("Ваши силы равны, вы расходитесь мирно...");
                        break;


                        case "Красный пушистый кот":
                        if (force > damage)
                            {   
                                Console.WriteLine($"\nСила врага: {damage}\nВаша сила: {force}");
                                Console.ForegroundColor = ConsoleColor.Green; 
                                Console.WriteLine($"\nВы бьете {her}, он загорается красным пламенем, и ваше сердце воспламеняется, теперь у вас не будет сердечно-сосудистых заболеваний");
                                hp += 10;
                                force -= 7;
                                Console.ResetColor();
                                
                            }
                        else if(force < damage)
                            {
                                hp = Luli(hp, force, damage, her);
                            }

                        else Console.WriteLine("Ваши силы равны, вы расходитесь мирно...");
                        break;


                        case "Зеленый пушистый кот":
                        if (force > damage)
                            {
                                Console.WriteLine($"\nСила врага: {damage}\nВаша сила: {force}");
                                Console.ForegroundColor = ConsoleColor.Green; 
                                Console.WriteLine($"\nВы бьете {her}, он сливается с травой и вы не попадаете по нему");
                                vesele -= 1;
                                force -= 2;
                                Console.ResetColor();
                                
                            }
                        else if(force < damage)
                            {
                                hp = Luli(hp, force, damage, her);
                            }

                        else Console.WriteLine("Ваши силы равны, вы расходитесь мирно...");
                        break;
                    }
 
                break;


                case '2':
                    switch (her)
                    {
                        case "Красная жаба":
                        Console.WriteLine($"\nВы гладите {her}, она Нагревается и взрывается, разбрызгивает яд");
                        hp -= 12;
                        vesele += 2;
                        break;


                        case "Зеленая жаба":
                        Console.WriteLine($"\nВы гладите {her}, она Улыбается и смотрит на вас родными глазами, от счастья лопается\n и запачкивает вашу одежду");
                        vesele -= 3;
                        break;

                        case "Красный жирный снегирь":
                        Console.WriteLine($"\nВы гладите {her}, он Улетает и какает вам на голову каменой рябиной");
                        vesele -= 5;
                        hp -= 3;
                        break;

                        case "Зеленый жирный снегирь":
                        Console.WriteLine($"\nВы гладите {her}, он Начинает дико танцевать рядом с вами, вас\nобжигают его страсти, но прикольно");
                        vesele += 4;
                        hp -= 2;
                        break;

                        case "Красный пушистый кот":
                        Console.WriteLine($"\nВы гладите {her}, Кот начинает мурчать и согревать вас внутри, облизывает вас\nсвоим огненным языком, но вам хорошо");
                        vesele += 20;
                        hp -= 1;
                        break;

                        case "Зеленый пушистый кот":
                        Console.WriteLine($"\nВы гладите {her}, Кот Не замечает вас, но потом начинает невероятно балдеть, в шерсти вы находите целительных блох");
                        hp += 20;
                        break;

                    }
                break;

                case '3':

                    switch (her)
                    {
                        case "Красная жаба":
                        Console.WriteLine($"\nВы шутите {her}, она Начинает от дикой ненависти к вашим шуткам прыгать и квакать, прыгает вам на голову, делает \nсальто и ударяет вас пяткой по уху");
                        hp -= 9;
                        break;
                        


                        case "Зеленая жаба":
                        Console.WriteLine($"\nВы шутите {her}, она Заценила шутки про евреев, пожала руку, но укусила вас");
                        vesele += 4;
                        hp -= 2;
                        break;

                        case "Красный жирный снегирь":
                        Console.WriteLine($"\nВы шутите {her}, он Ржал как бешеный, переписал на вас все свое имущество");
                        vesele += 20;
                        break;
                       

                        case "Зеленый жирный снегирь":
                        Console.WriteLine($"\nВы шутите {her}, он Кайфанул от хохмочек, показал\nкак делать упражнения на трицепс и дал терафлю");
                        force += 15;
                        hp += 10;
                        break;

                        case "Красный пушистый кот":
                        Console.WriteLine($"\nВы шутите {her}, он Вообще не понял, что означают ваши звуки,\nукусил вас своими огненными клыками и поцарапал вам животик, вы плачете");
                        vesele -= 5;
                        hp -= 6;
                        break;

                        case "Зеленый пушистый кот":
                        Console.WriteLine($"\nВы шутите {her}, он С помощью учебника по русскому языку осознает,\nчто вы ему сказали, тихо улыбается и убегает в лес рассказывать остальным вашу шутку");
                        
                        break;
                    }
                break;

                default:
                break;
            
            }

                    if (f_hp != hp)
                    {
                        if (hp > f_hp)
                        Console.WriteLine($"Здоровье увеличилось на: +{hp - f_hp}");

                        else 
                        Console.WriteLine($"Здоровье уменьшилось на: -{f_hp - hp}");

                    } 
                    if (f_force != force)
                    {
                        if (force > f_force)
                        Console.WriteLine($"Сила увеличилась на: +{force - f_force}");

                        else 
                        Console.WriteLine($"Сила уменьшилась на: -{f_force - force}");

                    } 

                    if (f_vesele != vesele)
                    {
                        if (vesele > f_vesele)
                        Console.WriteLine($"Веселье увеличилось на: +{vesele - f_vesele}");

                        else 
                        Console.WriteLine($"Веселье уменьшилось на: -{f_vesele - vesele}");

                    } 



        Console.WriteLine("\n\nВернуться в меню(любая кнопка):"); Console.ReadKey();


        }

        

        static void Libr(ref short force, ref byte polki , ref byte book)
        {
            bool flag = true;
            


            while (flag)
            {
                Console.Clear();
                Console.WriteLine($"\n\n     --библиотека--\n");
                Console.Write("Вас встречает старый бобер библиотекарь\nПеретаскивайте тяжелые шкафы и получите книги\n\n1) Двигать шкафы\n2) Купить книгу\n3) Вернуться в меню\n\nВведите цифру: ");
                char choice = Convert.ToChar(Console.ReadLine());


                switch (choice)
                {
                    case '1':
                        Console.Clear();
                        Console.WriteLine($"\n\n     --библиотека--\n");
                        Console.Write("\n1) Двинуть шкаф (15 силы = 1 полка)\n2) Назад\n\nВведите цифру: ") ; char choice1 = Convert.ToChar(Console.ReadLine());
                        switch (choice1)
                        {
                            case '1':
                            if (force - 15 > 0)
                                {
                                    force -= 15;
                                    polki += 1;
                                    Console.ForegroundColor = ConsoleColor.Green; 
                                    Console.WriteLine($"\nВы потратили 15 силы и получили 1 полку\n");
                                    Console.ResetColor();

                                    Console.Write($"Вернуться в меню(любая кнопка):\n");
                                    Console.ReadKey();
                                }

                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;     
                                    Console.Write($"Недостаточно силы:\n");
                                    Console.ResetColor();
                                    Console.Write($"Вернуться в меню(любая кнопка):\n");
                                    Console.ReadKey();
                                }
                            
                            break;

                            case '2':
                            break;
                        }

                    break;


                    case '2':
                    Console.Clear();
                    Console.WriteLine($"\n\n     --библиотека--\n");
                    Console.Write($"\nКоличество ваших книг = {book} ") ;
                    Console.Write($"\nКоличество передвинутых шкафово = {polki} ") ;
                    Console.Write("\n1) Заслужить книгу (1 полка = 1 книга)\n2) Назад\n\nВведите цифру: ") ; char choice2 = Convert.ToChar(Console.ReadLine());

                    switch (choice2)
                        {
                            case '1':
                            if (polki >0){
                                Console.ForegroundColor = ConsoleColor.Green; 
                                Console.WriteLine($"\nВы потратили 1 шкаф и получили 1 книгу\n");
                                Console.ResetColor();
                                

                                book += 1;
                                polki -= 1;
                                Console.Write($"Вернуться в меню(любая кнопка):\n");
                                Console.ReadKey();
                            } 
                            else
                                {
                                Console.ForegroundColor = ConsoleColor.Red;     
                                Console.Write($"Недостаточно полок:\n");
                                Console.ResetColor();
                                Console.Write($"Вернуться в меню(любая кнопка):\n");
                                Console.ReadKey();
                                }

                            
                            break;

                            case '2':
                            break;
                        }

                    break;

                    case '3':
                    flag = false;
                    break;


                    default:
                    break;
                }
                
                
            }
        }

        static void Main()
        {

          short hp, force,  vesele;
          bool flag = true;
          byte polki = 0, book = 0;
          hp=100; force =35; vesele = 35;


          Console.WriteLine("\n\nДобро пожаловать в игру дикий бобер!");
          Thread.Sleep(3000);
            while (flag)
            {
                
            
            switch (Menu(ref  hp, ref  force, ref  vesele, ref  flag))
            {
                
                case '1':
                        Console.Clear();
                        Console.Write($"\n\n     --характеристики--\n\nЗдоровье: {hp}\nCилушка: {force}\nВеселье: {vesele}\n\nВернуться в меню(любая кнопка):\n");
                        Console.ReadKey();                        
                        break;

                case '2':
                        Console.Clear();
                        Console.WriteLine($"\n\n     --тренировка--\n\nРешите три примера (макс. +3 cилушки)");
                        force = Trenerovka(force);

                        Console.WriteLine($"\n\nТренировка окончена...");
                        Thread.Sleep(2500);
                                               
                        break;

                case '3':
                        Console.Clear();
                        Console.WriteLine($"\n\n     --лес--\n\nВы входите в лес...");

                        Forest(ref hp, ref force, ref vesele);

                break;

                case '4':
                    
                    
                    Libr(ref force, ref polki, ref book);
                    
                break;

                default:
                break;
            }



            }
            
        
    
            



          
          
            
        }
    }


}