#include <iostream>
#include <windows.h>
#include <conio.h>
#include <cstdlib>
#include <ctime>
#include <string>
using namespace std;

void printMenu();
void cursorHide();
void printLogo();
void functionChotaBoss();
void aboutGame();
void gotoxy(int x, int y);
void printTable();
void printEntity(int x, int y, const string entity[], int rows);
void eraseEntityboss(int x, int y, const string entity[], int rows);
void eraseEntity(int x, int y, const string entity[], int rows);

void moveEnemy1();
void moveEnemy2();
void moveEnemy3();
void bossEnemyMove();
void drawBossBullet();
void bossFiring();
void bossbulletMove();
void eraseBossBullet();
void printBoss();
void initializeBossBullet();
void drawExplosion(int x, int y);
void bossRunFunction();
bool checkCollision(int bulletX, int bulletY, int x, int y, int width, int height);
void checkPlayerBulletWithEnemy();
void checkEnemyWithPlayerAndBullets();

void firing();
void enemyFiring();
void initializeBullets();
void initializeEnemyBullets();
void movePlayerLeft();
void movePlayerRight();
void movePlayerUp();
void movePlayerDown();
char getCharAtxy(short int x, short int y);
void gameOver();
void printScore();
void moveBullet();
void moveEnemyBullet();
void initializeGrid();
bool isPlayerHit();
void printBossScore();
void printLevel2();
void level1EnemyFunction();
void Level1EnemyBulletMove();
void Level1EnemyFiring();
void level1EnemyMove();
void initializeEnemyOneBullets();
void drawEnemyOneBullets();
void collisionEnemyOneByBullet();
void collisionEnemyOneByPlayer();
void printEnemyOneScore();
void gameOverEnemyOne();
void printLevel3();
void printLevel1();

void renderBuffer();
void eraseEntityPartially(int oldx, int oldy, const string entity[], int rows, int columns);
void clearBuffer();

const string bulletShape[] = {
    "  "};
const int maxWidth = 80;
const int maxHeight = 25;
char grid[maxWidth][maxHeight];

int lives = 5;
int score = 10;

const int maxBullets = 10;
int bulletX[maxBullets];
int bulletY[maxBullets];
bool bulletActive[maxBullets];

const int maxEnemyBullets = 5;
int enemyBulletX[3][maxEnemyBullets];
int enemyBulletY[3][maxEnemyBullets];
bool enemyBulletActive[3][maxEnemyBullets];

const int maxBossBullets = 3;
int bossBulletX[maxBossBullets];
int bossBulletY[maxBossBullets];
bool bossBulletActive[maxBossBullets];

char screenBuffer[maxHeight][maxWidth];

int level1EnemyX = 73;
int level1EnemyY = 2;
bool level1EnemyState = true;
int level1EnemyWidth = 10;
int level1EnemyHeight = 2;
int enemyOneHealth = 15;

const int enemyOneBullet = 10;
int enemyOneBulletX[enemyOneBullet];
int enemyOneBulletY[enemyOneBullet];
bool enemyOneBulletActive[enemyOneBullet];

int bossX = 3;
int bossY = 2;
bool bossLeftState = false;

int enemyX = 3, enemyY = 3;
bool state1 = false;
int enemyX2 = 72, enemyY2 = 7;
bool state2 = false;
bool state3 = false;
int enemyX3 = 60, enemyY3 = 5;
int playerX = 20, playerY = 23;

int enemy1Health = 20, enemy2Health = 20, enemy3Health = 20;
int bossEnemyHealth = 50;
const string oneEnemy[] =
    {
        "< $ $ > ",
        "/ | \\"};
const string enemyShape[] = {
    "  (**)  ",
    " || || "};

int playerWidth = 8;
int playerHeight = 2;
const string playerShape[] = {
    "  {oo}  ",
    " // \\\\ "};
const string explosionEffect[] = {
    "  *  ",
    " *** ",
    "  *  ",
};
const string bossShape[] = {
    "      .\"`\".    ",
    "  .-./ _=_ \\.-.  ",
    " {  (,(oYo),) }} ",
    " {{ |   \"   |} } ",
    "  { { \\(---)/  }}",
    " {{  }'-=-'{ } }",
    " { { }._:_.{  }}",
    " {{  } -:- { } }",
    " {_{ }`===`{  _}",
    "((((\\)     (/))))"};

void updateGrid(int x, int y, const string entity[], int rows, char symbol);
bool isCollision(int x, int y, const string entity[], int rows);
main()
{
    bossRunFunction();
}
void printBoss()
{
    for (int i = 0; i < 10; i++) 
    {
        gotoxy(bossX, bossY + i); 
        cout << bossShape[i];    
    }
}


void bossEnemyMove()
{
    if (bossLeftState == false && bossX + 17 < maxWidth)
    {
        bossX++;
    }
    if (bossX + 17 >= maxWidth)
    {
        bossLeftState = true;
    }
    if (bossLeftState == true && bossX > 5)
    {
        bossX--;
    }
    if (bossX <= 5)
    {
        bossLeftState = false;
    }
}
void eraseEntityboss(int x,int y,const string entity[],int rows)
{
    for(int i=0;i<rows;i++)
    {
        gotoxy(x,y+i);

        cout<<"                      ";
        
    }
    
}



void initializeGrid()
{
    for (int x = 0; x < maxWidth; x++)
    {
        for (int y = 0; y < maxHeight; y++)
        {
            grid[x][y] = ' ';
        }
    }
}

void updateGrid(int x, int y, const string entity[], int rows, char symbol)
{
    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < entity[i].length(); j++)
        {
            if (x + j < maxWidth && y + i < maxHeight)
            {
                grid[x + j][y + i] = symbol;
            }
        }
    }
}

void bossbulletMove()
{
    for (int i = 0; i < maxBossBullets; i++)
    {
        if (bossBulletActive[i])
        {
            gotoxy(bossBulletX[i], bossBulletY[i]);
            cout << "  ";
            bossBulletY[i]++;
            if (bossBulletY[i] >= maxHeight - 2)
            {
                bossBulletActive[i] = false;
                drawExplosion(bossBulletX[i], bossBulletY[i] - 1);
            }
            else
            {
                gotoxy(bossBulletX[i], bossBulletY[i]);
                cout << " ||| ";
            }
        }
    }
}
void initializeBossBullet()
{
    for (int i = 0; i < maxBossBullets; i++)
    {
        bossBulletX[i] = 0;
        bossBulletY[i] = 0;
        bossBulletActive[i] = false;
    }
}
void bossFiring()
{
    static int fireCount = 0;
    fireCount++;
    if (fireCount > 20)
    {
        for (int i = 0; i < maxBossBullets; i++)
        {
            if (!bossBulletActive[i])
            {
                bossBulletX[i] = bossX + 5;
                bossBulletY[i] = bossY + 10;
                bossBulletActive[i] = true;
                break;
            }
        }
        fireCount = 0;
    }
}
void drawExplosion(int x, int y)
{
    for (int i = 0; i < 3; i++)
    {
        gotoxy(x, y + i);
        cout << explosionEffect[i];
    }
    Sleep(60);
    eraseEntity(x, y, explosionEffect, 3);
}
void drawBossBullet()
{
    for (int i = 0; i < maxBossBullets; i++)
    {
        if (bossBulletActive[i])
        {
            gotoxy(bossBulletX[i], bossBulletY[i]);
            cout << " ||| ";
        }
    }
}
void eraseEntity(int x, int y, const string entity[], int rows)
{
    updateGrid(x, y, entity, rows, ' ');
    for (int i = 0; i < rows; i++)
    {
        gotoxy(x, y + i);
        for (int j = 0; j < entity[i].length(); j++)
        {
            cout << " ";
        }
    }
}
void eraseBossBullet()
{
    for (int i = 0; i < maxBossBullets; i++)
    {
        if (bossBulletActive[i])
        {
            gotoxy(bossBulletX[i], bossBulletY[i]);
            cout << "    ";
        }
    }
}
bool checkCollision(int bulletX, int bulletY, int x, int y, int width, int height)
{
    // Check if bullet's x and y coordinates are within the bounds of the player's position
    bool collisionX = (bulletX >= x && bulletX < x + width);
    bool collisionY = (bulletY >= y && bulletY < y + height);

    return collisionX && collisionY;
}
void checkPlayerBulletWithEnemy()
{
    for (int i = 0; i < maxBullets; i++)
    {
        if (bulletActive[i])
        {

            for (int row = 0; row < 10; row++)
            {
                for (int col = 0; col < 17; col++)
                {
                    if (bossShape[row][col] != ' ')
                    {
                        int bossPartX = bossX + col;
                        int bossPartY = bossY + row;

                        if (bulletX[i] == bossPartX && bulletY[i] == bossPartY)
                        {
                            bossEnemyHealth -= 2;
                            score += 1;
                            drawExplosion(bulletX[i], bulletY[i]);
                            bulletActive[i] = false;

                            // Check if the boss is defeated
                            if (bossEnemyHealth <= 0)
                            {

                                break;
                            }
                        }
                    }
                }
            }
        }
    }
}
void checkEnemyWithPlayerAndBullets()
{
    for (int i = 0; i < maxBossBullets; i++)
    {
        if (bossBulletActive[i])
        {
            // check the first row
            for (int r = 0; r < 2; r++)
            {
                // check through first row of every column
                for (int c = 0; c < 8; c++)
                {
                    if (playerShape[r][c] != ' ')
                    {
                        int playerPartX = playerX + c;
                        int playerPartY = playerY + r;
                        if (bossBulletX[i] == playerPartX && bossBulletY[i] == playerPartY)
                        {
                            lives--;
                            eraseEntity(playerX, playerY, oneEnemy, 2);

                            playerX = 23;
                            playerY = 23;
                            drawExplosion(bossBulletX[i], bossBulletY[i]);
                            bossBulletActive[i] = false;
                            if (lives <= 0)
                            {
                                gotoxy(50, 20);
                                cout << "Game Over ";
                            }
                        }
                    }
                }
            }
        }
    }

    // check for the touching

    // first row
    for (int row = 0; row < 10; row++)
    {
        // colums of every row

        // width
        for (int col = 0; col < 17; col++)
        {
            // check if found the option
            if (bossShape[row][col] != ' ')
            {
                // boss part adjust
                int bossPartX = bossX + col;
                // boss y part

                int bossPartY = bossY + row;

                // Check if the player's position overlaps with the boss's body
                if (checkCollision(playerX, playerY, bossPartX, bossPartY, 3, 2))
                {
                    lives -= 1;
                    playerX = 23;
                    playerY = 23;
                    // Check for the lives

                    if (lives <= 0)
                    {
                        gotoxy(100, 50);
                        cout << "Game Over" << endl;
                        return;
                    }
                }
            }
        }
    }
}

void bossRunFunction()
{
    lives = 5;
    bossEnemyHealth = 50;
    score = 0;
    playerX = 20;
    playerY = 23;
    system("Color 03");
    system("cls");
    printTable();
    initializeGrid();

    while (lives > 0 && bossEnemyHealth > 0)
    {
        eraseEntity(playerX,playerY,playerShape,2);
        

        eraseBossBullet();
        bossFiring();
        bossbulletMove();

        eraseEntity(bossX,bossY,bossShape,10);
        bossEnemyMove();
        printBoss();
        printBossScore();
        if (lives <= 0)
        {
            system("cls");
            gotoxy(100, 50);

            cout << "_______  _______  _______  _______    _______           _______  _______ " << endl;
            cout << "(  ____ \\(  ___  )(       )(  ____ \\  (  ___  )|\\     /|(  ____ \\(  ____ )" << endl;
            cout << "| (    \\/| (   ) || () () || (    \\/  | (   ) || )   ( || (    \\/| (    )|" << endl;
            cout << "| |      | (___) || || || || (__      | |   | || |   | || (__    | (____)|" << endl;
            cout << "| | ____ |  ___  || |(_)| ||  __)     | |   | |( (   ) )|  __)   |     __)" << endl;
            cout << "| | \\_  )| (   ) || |   | || (        | |   | | \\ \\_/ / | (      | (\\ (" << endl;
            cout << "| (___) || )   ( || )   ( || (____/\\  | (___) |  \\   /  | (____/\\| ) \\ \\__" << endl;
            cout << "(_______)|/     \\||/     \\|(_______/  (_______)   \\_/   (_______/|/   \\__/" << endl;
            Sleep(500);
            break;
        }
        if (bossEnemyHealth == 0)
        {
            system("cls");
            gotoxy(50, 20);
            cout << "          _______                     _________ _       " << endl;
            cout << "|\\     /|(  ___  )|\\     /|  |\\     /|\\__   __/( (    /|" << endl;
            cout << "( \\   / )| (   ) || )   ( |  | )   ( |   ) (   |  \\  ( |" << endl;
            cout << " \\ (_) / | |   | || |   | |  | | _ | |   | |   |   \\ | |" << endl;
            cout << "  \\   /  | |   | || |   | |  | |( )| |   | |   | (\\ \\) |" << endl;
            cout << "   ) (   | |   | || |   | |  | || || |   | |   | | \\   |" << endl;
            cout << "   | |   | (___) || (___) |  | () () |___) (___| )  \\  |" << endl;
            cout << "   \\_/   (_______)(_______)  (_______)\\_______/|/    )_)" << endl;
            Sleep(500);
            break;
        }

        Sleep(5);
    }
}
void printBossScore()
{
    gotoxy(93, 5);
    cout << "Score : " << score;
    gotoxy(93, 13);
    cout << "Boss health : " << bossEnemyHealth;
    gotoxy(93, 21);
    cout << "Player chances : " << lives;
}
void printTable()
{
    cout << R"( 
 ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%                                                                                   %                              %
%~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~%~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~%
)";
}
void printMenu()
{
    gotoxy(72, 26);
    cout << "Enter one of the following options : " << endl;
    gotoxy(72, 27);
    cout << "1.Go to level one " << endl;
    gotoxy(72, 28);
    cout << "2.Go to Level two " << endl;
    gotoxy(72, 29);
    cout << "3.Go to level three " << endl;
    gotoxy(72, 30);
    cout << "4.About the Game " << endl;
    gotoxy(72, 31);
    cout << "5.Exit " << endl;
}
void gotoxy(int x, int y)
{
    COORD coordinates;
    coordinates.X = x;
    coordinates.Y = y;
    SetConsoleCursorPosition(GetStdHandle(STD_OUTPUT_HANDLE), coordinates);
}