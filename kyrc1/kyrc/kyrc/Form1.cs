using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kyrc
{  
    public partial class Form1 : Form
    {
       // red_ghost.Location = new Point(277, 295);
        //purple_ghost.Location = new Point(346, 295);
        //blue_ghost.Location = new Point(277, 338);
        //orange_ghost.Location = new Point(346, 338);

        private int teleportX1 = 277; 
        private int teleportY1 = 295;
        private int teleportX2 = 346;
        private int teleportY2 = 295;
        private int teleportX3 = 277;
        private int teleportY3 = 338;
        private int teleportX4 = 346;
        private int teleportY4 = 338;
        private bool isPacmanInvincible = false;
        private int dx = 5; 
        private int dy = 0;
        private int score1 = 0;
        private int ghostsScore = 0;
        private int lives = 2;
        private const int TotalCoins = 133;  
        private Random random = new Random();
        private string currentDirection = "up";
        private string currentDirectionGhost1 = "up";
        private string currentDirectionGhost2 = "up";
        private string currentDirectionGhost3 = "up";
        private Timer timer;
        private Timer boostTimer;


        public Form1()
        {
          
            InitializeComponent();
            this.DoubleBuffered = true;
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;

            boostTimer = new Timer();
            boostTimer.Interval = 5000;
            boostTimer.Tick += BoostTimer_Tick;


            Start();
            timer.Stop();
            panel3.Visible = true;

        }
        
        private void CheckGhostCollisions()
        {
            foreach (Control c in this.Controls)
            {
                if (c is PictureBox && c.Tag != null && c.Tag.ToString() == "ghost")
                {
                    if (pictureBox5.Bounds.IntersectsWith(c.Bounds))
                    {
                        if (isPacmanInvincible)
                        {
                         
                            EatGhostP();
                           

                            if (c == red_ghost)
                            {
                                c.Location = new Point(teleportX1, teleportY1);
                            }
                            else if (c == purple_ghost)
                            {
                                c.Location = new Point(teleportX2, teleportY2);
                            }
                            else if (c == blue_ghost)
                            {
                                c.Location = new Point(teleportX3, teleportY3);
                            }
                            else if (c == orange_ghost)
                            {
                                c.Location = new Point(teleportX4, teleportY4);
                            }
                        }
                        else { 
                        DecreaseLives();
                        pictureBox5.Location = new Point(323, 642);
                        red_ghost.Location = new Point(277, 295);
                        purple_ghost.Location = new Point(346, 295);
                        blue_ghost.Location = new Point(277, 338);
                        orange_ghost.Location = new Point(346, 338);
                            }
                       }
                  }
              }
           }
        private void EatGhostP()
        {
            foreach (Control c in this.Controls)
            {
                if (c is PictureBox && c.Tag != null && c.Tag.ToString() == "ghost")
                {
                    if (pictureBox5.Bounds.IntersectsWith(c.Bounds))
                    {
                       
                        
                        ghostsScore++; // Увеличить счет
                        UpdateGhost(); // Обновить отображаемый счет
                    }
                }
            }
        }
        private void DecreaseLives()
        {
            lives--;
            if (lives == 1)
            {
                heart2.Visible = false;
            }
            else if (lives == 0)
            {
                heart1.Visible = false;
                timer.Stop();
                Lose();
            }
        }
        private void Start()
        {
            timer = new Timer();
            timer.Interval = 50;
            timer.Tick += Timer_Tick1;
            timer.Start();

    }
        private void Timer_Tick1(object sender, EventArgs e)
        {
          

            int originalX = pictureBox5.Left;
            int originalY = pictureBox5.Top;

            pictureBox5.Left += dx;
            pictureBox5.Top += dy;

            // Новый цикл foreach для проверки всех PictureBox с тегом "wall"
            foreach (Control c in this.Controls)
            {
                if (c is PictureBox && (string)c.Tag == "wall")
                {
                    if (pictureBox5.Bounds.IntersectsWith(c.Bounds))
                    {
                        // Если обнаружено столкновение, откатываем движение Пакмена
                        pictureBox5.Left = originalX;
                        pictureBox5.Top = originalY;
                        dx = 0; // Останавливаем пакмена
                        dy = 0;
                        break; // Прерываем цикл после обнаружения столкновения
                    }
                }
                if (c is PictureBox && (string)c.Tag == "wall2")
                {
                    if (pictureBox5.Bounds.IntersectsWith(c.Bounds))
                    {
                        // Если обнаружено столкновение, откатываем движение Пакмена
                        pictureBox5.Left = originalX;
                        pictureBox5.Top = originalY;
                        dx = 0; // Останавливаем пакмена
                        dy = 0;
                        break; // Прерываем цикл после обнаружения столкновения
                    }
                }
            }
            CheckGhostCollisions();
            UpdateGhost();
            MoveGhost(red_ghost);
            MoveGhost1(purple_ghost, ref currentDirectionGhost1);
            MoveGhost2(blue_ghost, ref currentDirectionGhost2); 
            MoveGhost3(orange_ghost, ref currentDirectionGhost3);
            Teleport();
            CheckCoin(); 
            Win();

        }
        private void MoveGhost3(PictureBox ghost, ref string currentDirection)
        {
            string newDirection = currentDirection;
            int originalLeft = ghost.Left;
            int originalTop = ghost.Top;

            switch (currentDirection)
            {
                case "up":
                    ghost.Top -= 6;
                    break;
                case "down":
                    ghost.Top += 6;
                    break;
                case "left":
                    ghost.Left -= 6;
                    break;
                case "right":
                    ghost.Left += 6;
                    break;
            }

            bool collisionDetected = false;
            foreach (Control c in Controls)
            {
                if (c.Tag != null && c.Tag.ToString() == "wall")
                {
                    if (ghost.Bounds.IntersectsWith(c.Bounds))
                    {
                        collisionDetected = true;
                        break;
                    }
                }
            }

            if (collisionDetected)
            {
                ghost.Left = originalLeft;
                ghost.Top = originalTop;
                newDirection = GetRandomDirection();
            }

            currentDirection = newDirection;
        }

        private void MoveGhost1(PictureBox ghost, ref string currentDirection)
        {
            string newDirection = currentDirection;
            int originalLeft = ghost.Left;
            int originalTop = ghost.Top;

            switch (currentDirection)
            {
                case "up":
                    ghost.Top -= 6;
                    break;
                case "down":
                    ghost.Top += 6;
                    break;
                case "left":
                    ghost.Left -= 6;
                    break;
                case "right":
                    ghost.Left += 6;
                    break;
            }

            bool collisionDetected = false;
            foreach (Control c in Controls)
            {
                if (c.Tag != null && c.Tag.ToString() == "wall")
                {
                    if (ghost.Bounds.IntersectsWith(c.Bounds))
                    {
                        collisionDetected = true;
                        break;
                    }
                }
            }

            if (collisionDetected)
            {
                ghost.Left = originalLeft;
                ghost.Top = originalTop;
                newDirection = GetRandomDirection();
            }

            currentDirection = newDirection;
        }

        private void MoveGhost2(PictureBox ghost, ref string currentDirection)
        {
            string newDirection = currentDirection;
            int originalLeft = ghost.Left;
            int originalTop = ghost.Top;

            switch (currentDirection)
            {
                case "up":
                    ghost.Top -= 6;
                    break;
                case "down":
                    ghost.Top += 6;
                    break;
                case "left":
                    ghost.Left -= 6;
                    break;
                case "right":
                    ghost.Left += 6;
                    break;
            }

            bool collisionDetected = false;
            foreach (Control c in Controls)
            {
                if (c.Tag != null && c.Tag.ToString() == "wall")
                {
                    if (ghost.Bounds.IntersectsWith(c.Bounds))
                    {
                        collisionDetected = true;
                        break;
                    }
                }
            }

            if (collisionDetected)
            {
                ghost.Left = originalLeft;
                ghost.Top = originalTop;
                newDirection = GetRandomDirection();
            }

            currentDirection = newDirection;
        }
        private void MoveGhost(PictureBox ghost)
        {
            string newDirection = currentDirection;
            int originalLeft = ghost.Left;
            int originalTop = ghost.Top;

            switch (currentDirection)
            {
                case "up":
                    ghost.Top -= 6;
                    break;
                case "down":
                    ghost.Top += 6;
                    break;
                case "left":
                    ghost.Left -= 6;
                    break;
                case "right":
                    ghost.Left += 6;
                    break;
            }

            bool collisionDetected = false;
            foreach (Control c in Controls)
            {
                if (c.Tag != null && c.Tag.ToString() == "wall")
                {
                    if (ghost.Bounds.IntersectsWith(c.Bounds))
                    {
                        collisionDetected = true;
                        break;
                    }
                }
            }

            if (collisionDetected)
            {
                ghost.Left = originalLeft; // Откатываем призрака назад
                ghost.Top = originalTop;
                newDirection = GetRandomDirection(); // Выбираем новое направление
            }

            currentDirection = newDirection;
        }

        private string GetRandomDirection()
        {
            Random rnd = new Random();
            int direction = rnd.Next(1, 5); // Генерируем случайное число от 1 до 4

            switch (direction)
            {
                case 1:
                    return "up";
                case 2:
                    return "down";
                case 3:
                    return "left";
                case 4:
                    return "right";
                default:
                    return currentDirection; // Возвращаем текущее направление по умолчанию
            }
        }
        private void PlayCoinSound()
        {
            
            System.Media.SoundPlayer player = new System.Media.SoundPlayer(Properties.Resources.coin);
            player.Play();
        }
        private void PlayWinSound()
        {
            
            System.Media.SoundPlayer player = new System.Media.SoundPlayer(Properties.Resources.win);
            player.Play();
        }
        private void PlayFailSound()
        {
            
            System.Media.SoundPlayer player = new System.Media.SoundPlayer(Properties.Resources.fail);
            player.Play();
        }

       private void PlayBoostSound2()
          {
             
              System.Media.SoundPlayer player = new System.Media.SoundPlayer(Properties.Resources.boost);
              player.Play();
          }
       
        

        private void CheckCoin()
        {
            foreach (Control c in this.Controls)
            {
                if (c is PictureBox && c.Tag != null)
                {
                    if (c.Tag.ToString() == "boost" && pictureBox5.Bounds.IntersectsWith(c.Bounds))
                    {
                       Controls.Remove(c);
                        c.Dispose();
                        ActivateBoost(); // Активируем Boost
                        PlayBoostSound2();
                        return;
                    }
                    else if (c.Tag.ToString() == "coin" && pictureBox5.Bounds.IntersectsWith(c.Bounds))
                    {
                       Controls.Remove(c);
                        c.Dispose();
                       PlayCoinSound();
                        score1++; // Увеличиваем счетчик монет
                        UpdateScore(); // Обновляем отображение счета
                    }
                }
            }
        }
        private void BoostTimer_Tick(object sender, EventArgs e)
        {
            // Остановка таймера и возврат к начальным состояниям
            boostTimer.Stop();
            // Восстанавливаем первоначальный вид призраков и состояния Пакмана
            isPacmanInvincible = false;
            SetNormalGhostImages(); 
        }
        private void SetNormalGhostImages()
        {
            red_ghost.Image = Properties.Resources.redgh;
            purple_ghost.Image = Properties.Resources.purplegh;
            blue_ghost.Image = Properties.Resources.bluegh;
            orange_ghost.Image = Properties.Resources.orangegh;
        }
        private void ActivateBoost()
        {  isPacmanInvincible = true;

            red_ghost.Image = Properties.Resources.eatghost; 
            purple_ghost.Image = Properties.Resources.eatghost;
            blue_ghost.Image = Properties.Resources.eatghost;
            orange_ghost.Image = Properties.Resources.eatghost;

            boostTimer.Stop();
            boostTimer.Start();
        }
        
        private void Win()
        {
            if (score1 >= TotalCoins)
            {
                timer.Stop(); // Остановить таймер и игру
                PlayWinSound();
                panel1.Visible = true;
                label1.Text = $"Score: {score1}";
                label3.Text = $"Eaten ghosts: {ghostsScore}";
            }
        }
        private void Lose()
        {
            
                timer.Stop();
            PlayFailSound();
                panel2.Visible = true;
                label9.Text = $"Score: {score1}";
            label8.Text = $"Eaten ghosts: {ghostsScore}";
        }
        private void UpdateScore()
        {
            labelScore.Text = $"Score: {score1}"; 
        }
        private void UpdateGhost()
        {
            label2.Text = $"Eaten ghosts: {ghostsScore}"; 
        }


        private void Teleport()
        {
           
            if (pictureBox5.Left < 0 - pictureBox5.Width / 2)
            {
                pictureBox5.Left = this.Width - pictureBox5.Width / 2;
            }
          
            else if (pictureBox5.Left > this.Width - pictureBox5.Width / 2)
            {
                pictureBox5.Left = 0 - pictureBox5.Width / 2;
            }
         
        }




        private Image pacmanLeft;
        private void Form1_Load(object sender, EventArgs e)
        {
            Focus();
            pacmanLeft = pictureBox5.Image;
        }
       
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        { // Рассчитываем новое направление движения, но не выполняем его еще
            int testDx = 0;
            int testDy = 0;
            switch (e.KeyCode)
            {
                case Keys.W: testDy = -5; break;
                case Keys.A: testDx = -5; break;
                case Keys.S: testDy = 5; break;
                case Keys.D: testDx = 5; break;
            }

            // Предполагаемое новое положение Пакмена для теста столкновения
            Rectangle futurePacmanBounds = new Rectangle(pictureBox5.Left + testDx, pictureBox5.Top + testDy, pictureBox5.Width, pictureBox5.Height);

            bool willCollideWithWall = false;

            foreach (Control control in this.Controls)
            {
                if (control is PictureBox && control.Tag != null && control.Tag.ToString() == "wall")
                {
                    if (futurePacmanBounds.IntersectsWith(control.Bounds))
                    {
                        // Не позволяем Пакмену двигаться в сторону, где есть столкновение со стеной
                        willCollideWithWall = true;
                        break;
                    }
                }
                if (control is PictureBox && control.Tag != null && control.Tag.ToString() == "wall2")
                {
                    if (futurePacmanBounds.IntersectsWith(control.Bounds))
                    {
                        // Не позволяем Пакмену двигаться в сторону, где есть столкновение со стеной
                        willCollideWithWall = true;
                        break;
                    }
                }
            }

            // Изменяем направление движения, только если нет столкновения
            if (!willCollideWithWall)
            {
                dx = testDx;
                dy = testDy; 
                UpdatePacmanGif(testDx, testDy);
            }
            // Если столкновение предполагается на новом пути, оставляем dx и dy без изменений

        }
        private bool checkuptade = false;
        private bool checkuptade1 = false;
        private bool checkuptade2 = false;
        private bool checkuptade3 = false;


        private void UpdatePacmanGif(int dx, int dy)
        {
            
            if (dx == 5 && checkuptade == false)  // вправо
            {
                
                pictureBox5.Image = Properties.Resources.rightp;
                checkuptade = true;
                checkuptade1 = false; checkuptade2 = false; checkuptade3 = false;

            }
            else if (dx == -5 && checkuptade1 == false) // влево
            {
               

                pictureBox5.Image = Properties.Resources.leftp;
                checkuptade1 = true;
                checkuptade = false; checkuptade2 = false; checkuptade3 = false;

            }
            else if (dy == -5 && checkuptade2 == false) // вверх
            {
                

                pictureBox5.Image = Properties.Resources.topp;
                checkuptade2 = true;
                checkuptade = false; checkuptade1 = false; checkuptade3 = false;
            }
            else if (dy == 5 && checkuptade3 == false) //  вниз
            {
               

                pictureBox5.Image = Properties.Resources.bottomp;
                checkuptade3 = true;
                checkuptade = false; checkuptade1 = false; checkuptade2 = false;
            }
        }
        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox76_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox99_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RestartApplication();
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            RestartApplication();
        
        }
        private void RestartApplication()
        {
            
            System.Diagnostics.Process.Start(Application.ExecutablePath);

          
            Application.Exit();
        }

        private void button6_Click(object sender, EventArgs e)
        {
          
         
           
        }

        private void labelScore_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
           
            panel3.Visible = false;
            timer.Start(); this.Focus();
        }
    }
}


