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
void eraseEntity(int x, int y, const string entity[], int rows);
void moveEnemy1();
void moveEnemy2();
void moveEnemy3();
void bossEnemyMove();
void drawBossBullet();
void bossFiring();
void bossbulletMove();
void eraseBossBullet();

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
void printBoss();
void initializeBossBullet();
void drawExplosion(int x,int y);
const int maxWidth = 80;
const int maxHeight = 25;
char grid[maxWidth][maxHeight];

int lives = 3;
int score = 0;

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

const string explosionEffect[]={
    "  *  ",
    " *** ",
    "  *  ",
};
const string enemyShape[] = {
    "  (**)  ",
    " || || "};

const string playerShape[] = {
    "  {oo}  ",
    " // \\\\ "};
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
bool checkCollision(int bulletX, int bulletY, int x, int y,int width,int height);

main()
{
    initializeBossBullet();
    system("cls");
    while (true)
    {
        eraseBossBullet();
        bossFiring();
        bossbulletMove();
        drawBossBullet();

        printBoss();
        Sleep(100);
    }
}
void printBoss()
{
    eraseEntity(bossX, bossY, bossShape, 10);
    bossEnemyMove();
    printEntity(bossX, bossY, bossShape, 10);
}
void bossEnemyMove()
{
    if (bossLeftState == false && bossX <= 60)
    {
        bossX++;
    }
    if (bossX >= 61)
    {
        bossLeftState = true;
    }
    if (bossLeftState == true && bossX >= 5)
    {
        bossX--;
    }
    if (bossX <= 4)
    {
        bossLeftState = false;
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
        fireCount=0;
    }
}
void bossbulletMove()
{
    for (int i = 0; i < maxBossBullets; i++)
    {
        if (bossBulletActive[i])
        {
            gotoxy(bossBulletX[i],bossBulletY[i]);
            cout<<"  ";
            bossBulletY[i]++;
            if (bossBulletY[i] >= maxHeight)
            {
                bossBulletActive[i] = false;
                drawExplosion(bossBulletX[i],bossBulletY[i]-1);
            }
            else
            {
                gotoxy(bossBulletX[i],bossBulletY[i]);
                cout<<" || ";
            }
        }
    }
}
void drawExplosion(int x,int y)
{
    for(int i=0;i<3;i++)
    {
        gotoxy(x,y+i);
        cout<<explosionEffect[i];
    }
    Sleep(60);
    eraseEntity(x,y,explosionEffect,3);
}
void drawBossBullet()
{
    for (int i = 0; i < maxBossBullets; i++)
    {
        if (bossBulletActive[i])
        {
            gotoxy(bossBulletX[i], bossBulletY[i]);
        //     cout << R"(
        //      .---.
        //      |---|
        //      |---|
        //      |---|
        //  .---^ - ^---.
        //  :___________:
        //     |  |//|
        //     |  |//|
        //     |  |//|
        //     |  |//|
        //     |  |//|
        //     |  |//|
        //     |  |.-|
        //     |.-'**|
        //      \***/
        //       \*/
        //        V 
        //     )";
        cout<<" || ";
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
            cout << "   ";
        }
    }
}
void gotoxy(int x, int y)
{
    COORD coordinates;
    coordinates.X = x;
    coordinates.Y = y;
    SetConsoleCursorPosition(GetStdHandle(STD_OUTPUT_HANDLE), coordinates);
}

void printEntity(int x, int y, const string entity[], int rows)
{
    updateGrid(x, y, entity, rows, 'X');
    for (int i = 0; i < rows; i++)
    {
        gotoxy(x, y + i);
        cout << entity[i];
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
char getCharAtxy(short int x, short int y)
{
    CHAR_INFO ci;
    COORD xy = {0, 0};
    SMALL_RECT rect = {x, y, x, y};
    COORD coordBufSize = {1, 1};
    return ReadConsoleOutput(GetStdHandle(STD_OUTPUT_HANDLE), &ci, coordBufSize, xy, &rect) ? ci.Char.AsciiChar : ' ';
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
            grid[x + j][y + i] = symbol;
        }
    }
}