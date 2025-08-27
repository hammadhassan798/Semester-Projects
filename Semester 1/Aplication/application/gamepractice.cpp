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

const string bulletShape[] = {
    "  "};
const int maxWidth = 80;
const int maxHeight = 25;
char grid[maxWidth][maxHeight];

int lives = 5;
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
int bossEnemyHealth = 50;

const string enemyShape[] = {
    "  (**)  ",
    " || || "};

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
    cursorHide();
    initializeBossBullet();
    system("cls");
    string option;
    while (true)
    {
        printLogo();
        printMenu();
        cin >> option;
        if (option == "1")
        {
            printLevel2();
            functionChotaBoss();
        }
        else if (option == "2")
        {
            bossRunFunction();
        }
        else if (option == "3")
        {
            system("cls");
            // printLogo();
            aboutGame();
        }
        else if (option == "4")
        {
            break;
        }
        else
        {
            printLogo();
            gotoxy(10,35);
            cout << "Invalid input " << option << endl;
        }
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
            grid[x + j][y + i] = symbol;
        }
    }
}

bool isCollision(int x, int y, const string entity[], int rows)
{
    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < entity[i].length(); j++)
        {
            if (grid[x + j][y + i] != ' ')
                return true;
        }
    }
    return false;
}

void initializeBullets()
{
    for (int i = 0; i < maxBullets; i++)
    {
        bulletActive[i] = false;
    }
}
void initializeEnemyBullets()
{
    for (int i = 0; i < maxEnemyBullets; i++)
    {
        for (int j = 0; j < maxEnemyBullets; j++)
        {
            enemyBulletActive[i][j] = false;
        }
    }
}

void enemyFiring()
{
    for (int i = 0; i < 3; i++)
    {
        for (int j = 0; j < maxEnemyBullets; j++)
        {
            if (!enemyBulletActive[i][j])
            {
                int bulletStartX = 0, bulletStartY = 0;
                if (i == 0 && enemy1Health > 0)
                {
                    bulletStartX = enemyX + 3;
                    bulletStartY = enemyY + 2;
                }
                else if (i == 1 && enemy2Health > 0)
                {
                    bulletStartX = enemyX2 + 3;
                    bulletStartY = enemyY2 + 2;
                }
                else if (i == 2 && enemy3Health > 0)
                {
                    bulletStartX = enemyX3 + 3;
                    bulletStartY = enemyY3 + 2;
                }

                enemyBulletX[i][j] = bulletStartX;
                enemyBulletY[i][j] = bulletStartY;
                enemyBulletActive[i][j] = true;
                break;
            }
        }
    }
}
void firing()
{

    for (int i = 0; i < maxBullets; i++)
    {
        if (!bulletActive[i])
        {
            bulletX[i] = playerX + 3;
            bulletY[i] = playerY - 1;
            bulletActive[i] = true;

            break;
        }
    }
}

void printScore()
{
    gotoxy(100, 4);
    cout << "Score : " << score << endl;
    gotoxy(100, 5);

    cout << "Enemy1 : " << enemy1Health << endl;
    gotoxy(100, 6);

    cout << "Enemy2 : " << enemy2Health << endl;
    gotoxy(100, 7);

    cout << "Enemy3 : " << enemy3Health << endl;
    gotoxy(100, 8);
    cout << "Chance : " << lives << endl;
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

void movePlayerLeft()
{
    if (playerX - 1 > 3 && grid[playerX - 1][playerY] == ' ')
    {
        eraseEntity(playerX, playerY, playerShape, 2);
        playerX--;
        printEntity(playerX, playerY, playerShape, 2);
    }
}

void movePlayerRight()
{
    if (playerX + 8 < maxWidth && grid[playerX + 8][playerY] == ' ')
    {
        eraseEntity(playerX, playerY, playerShape, 2);
        playerX++;
        printEntity(playerX, playerY, playerShape, 2);
    }
}
void movePlayerUp()
{
    if (playerY > 3 && grid[playerX][playerY - 1] == ' ') 
    {
        eraseEntity(playerX, playerY, playerShape, 2); // Erase the player from the current position
        playerY--;                                     
        printEntity(playerX, playerY, playerShape, 2); 
    }
}

void movePlayerDown()
{
    if (playerY + 2 < maxHeight && grid[playerX][playerY + 2] == ' ') // Check if player may move down
    {
        eraseEntity(playerX, playerY, playerShape, 2); // Erase the player from the current position
        playerY++;                                     
        printEntity(playerX, playerY, playerShape, 2); 
    }
}

void moveEnemy1()
{
    if (enemyX < 70 && state1 == false && enemyY < maxHeight - 4)
    {
        enemyX++;
        enemyY++;
    }
    if (enemyX >= 70 || enemyY >= maxHeight - 4)
    {
        state1 = true;
    }
    if (state1 == true && enemyX > 3 && enemyY > 3)
    {
        enemyX--;
        enemyY--;
    }
    if (enemyX <= 3 || enemyY <= 3)
    {
        state1 = false;
    }
}
// Add movement for enemy 2
void moveEnemy2()
{
    if (state2 == false && enemyX2 < maxWidth - 8)
    {
        enemyX2++;
    }
    else
    {
        state2 = true;
        enemyX2--;
    }

    if (state2 == true && enemyX2 <= 3)
    {
        state2 = false;
    }
}

void moveEnemy3()
{
    if (state3 == false && enemyY3 < maxHeight - 4)
    {
        enemyY3++;
    }
    else
    {
        state3 = true;
        enemyY3--;
    }

    if (state3 == true && enemyY3 <= 3)
    {
        state3 = false;
    }
}

void moveEnemyBullet()
{

    for (int i = 0; i < 3; i++)
    {
        for (int j = 0; j < maxEnemyBullets; j++)
        {
            if (enemyBulletActive[i][j]) 

            {
                 if ((i == 0 && enemy1Health <= 0) || (i == 1 && enemy2Health <= 0) || (i == 2 && enemy3Health <= 0))
                {
                    enemyBulletActive[i][j] = false; // Deactivate bullet
                    eraseEntity(enemyBulletX[i][j],enemyBulletY[i][j],bulletShape,1);
                    continue;  // Skip the rest of the logic for this bullet
                }
                gotoxy(enemyBulletX[i][j], enemyBulletY[i][j]);
                cout << " ";
                enemyBulletY[i][j]++;
                if (enemyBulletY[i][j] >= maxHeight)
                {
                    enemyBulletActive[i][j] = false;
                }
                else
                {
                    if (enemyBulletX[i][j] >= playerX && enemyBulletX[i][j] < playerX + 8 &&
                        enemyBulletY[i][j] >= playerY && enemyBulletY[i][j] < playerY + 2)
                    {
                        lives--;
                        if (lives == 0)
                        {
                            gameOver();
                            return;
                        }
                    }
                    else
                    {
                        gotoxy(enemyBulletX[i][j], enemyBulletY[i][j]);
                        cout << "*";
                    }
                }
            }
        }
    }
}
void moveBullet()
{
    for (int i = 0; i < maxBullets; i++)
    {
        if (bulletActive[i])
        {
            // Erase bullet
            gotoxy(bulletX[i], bulletY[i]);
            cout << " ";
            bulletY[i]--;

            // Check if bullet goes out of bounds
            if (bulletY[i] < 3)
            {
                bulletActive[i] = false;
            }
            else
            {

                if (bulletX[i] >= enemyX && bulletX[i] < enemyX + 8 &&
                    bulletY[i] >= enemyY && bulletY[i] < enemyY + 2)
                {
                    if (enemy1Health > 0)
                    {

                        bulletActive[i] = false;
                        enemy1Health--;
                        score += 1;
                    }
                    if (enemy1Health <= 0)
                    {

                        eraseEntity(enemyX, enemyY, enemyShape, 2);
                    }
                    eraseEntity(bulletX[i], bulletY[i], bulletShape, 1); // Erase
                }

                else if (bulletX[i] >= enemyX2 && bulletX[i] < enemyX2 + 8 &&
                         bulletY[i] >= enemyY2 && bulletY[i] < enemyY2 + 2)
                {
                    if (enemy2Health > 0)
                    {

                        bulletActive[i] = false;
                        enemy2Health--;
                        score += 1;
                        
                    }
                    if (enemy2Health <= 0)
                        {

                            eraseEntity(enemyX2, enemyY2, enemyShape, 2);
                        }
                        eraseEntity(bulletX[i], bulletY[i], bulletShape, 1); // Erase bullet
                }

                else if (bulletX[i] >= enemyX3 && bulletX[i] < enemyX3 + 8 &&
                         bulletY[i] >= enemyY3 && bulletY[i] < enemyY3 + 2)
                {
                    if (enemy3Health > 0)
                    {

                        bulletActive[i] = false;
                        enemy3Health--;
                        score += 1;

                       
                    }
                     if (enemy3Health <= 0)
                        {

                            eraseEntity(enemyX3, enemyY3, enemyShape, 2);
                        }
                        eraseEntity(bulletX[i], bulletY[i], bulletShape, 1); // Erase bullet
                }
                else
                {
                    // Draw bullet
                    gotoxy(bulletX[i], bulletY[i]);
                    cout << "|";
                }
            }
        }
    }
}

bool isPlayerHit()
{
    if ((playerX >= enemyX && playerX < enemyX + 8 &&
         playerY >= enemyY && playerY < enemyY + 2 && enemy1Health > 0) ||
        (playerX >= enemyX2 && playerX < enemyX2 + 8 &&
         playerY >= enemyY2 && playerY < enemyY2 + 2 && enemy2Health > 0) ||
        (playerX >= enemyX3 && playerX < enemyX3 + 8 &&
         playerY >= enemyY3 && playerY < enemyY3 + 2 && enemy3Health > 0))
    {
        lives--;
        if (lives == 0)
        {
            return true;
        }
    }
    return false;
}

// Game Over 
void gameOver()
{
    system("cls");
    gotoxy(35, 12);
    if (enemy1Health <= 0 && enemy2Health <= 0 && enemy3Health <= 0)
    {
        cout << "You Win!";
    }
    else
    {
        cout << "Game Over!";
    }
    gotoxy(35, 13);
    cout << "Your Score: " << score << endl;

    cout << "Choose one of the following option : " << endl;
    cout << "1.Play Again." << endl;
    cout << "2,Exit " << endl;
    string option;
    while (true)

    {
        gotoxy(35, 13);
        cout << "Enter your choice: ";
        cin >> option;
        if (option == "1")
        {
            score = 0;
            enemy1Health = 20;
            enemy2Health = 20;
            enemy3Health = 20;
            playerX = 20;
            playerY = 23;
            enemyX = 3;
            enemyY = 3;
            enemyX2 = 6;
            enemyY2 = 4;
            enemyX3 = 60;
            enemyY3 = 5;
            lives = 5;
            initializeBullets();
            main();
        }
        else if (option == "2")
        {
            exit(0);
        }
        else
        {
            cout << "Invalid input : " << option;
        }
    }
}
void functionChotaBoss()
{
    system("Color 02");
    system("cls");
    printTable();
    initializeGrid();
    initializeBullets();
    initializeEnemyBullets();

    printEntity(playerX, playerY, playerShape, 2);

    while (true)
    {
        // Check if the player is hit
        if (isPlayerHit())
        {
            if (lives == 0)
            {
                gameOver();
            }
        }
        if (enemy1Health <= 0 && enemy2Health <= 0 && enemy3Health <= 0)
        {
            gameOver();
            break;
        }

        if (enemy1Health > 0)
        {
            eraseEntity(enemyX, enemyY, enemyShape, 2);
            moveEnemy1();
            printEntity(enemyX, enemyY, enemyShape, 2);
        }

        if (enemy2Health > 0)
        {
            eraseEntity(enemyX2, enemyY2, enemyShape, 2);
            moveEnemy2();
            printEntity(enemyX2, enemyY2, enemyShape, 2);
        }

        if (enemy3Health > 0)
        {
            eraseEntity(enemyX3, enemyY3, enemyShape, 2);
            moveEnemy3();
            printEntity(enemyX3, enemyY3, enemyShape, 2);
        }

        if (GetAsyncKeyState(VK_LEFT))
        {

            movePlayerLeft();
        }
        if (GetAsyncKeyState(VK_RIGHT))
        {

            movePlayerRight();
        }
        if (GetAsyncKeyState(VK_DOWN))
        {

            movePlayerDown();
        }
        if (GetAsyncKeyState(VK_UP))
        {

            movePlayerUp();
        }
        if (GetAsyncKeyState(VK_SPACE))
        {

            firing();
        }
        moveBullet();
        moveEnemyBullet();
        enemyFiring();
        printScore();
        Sleep(50);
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
        fireCount = 0;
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
                // drawBossBullet();
            }
        }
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
    if (bulletX >= x && bulletX < x + width && bulletY >= y && bulletY < y + height)
    {
        return true;
    }
    return false;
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
                                gotoxy(50, 50);
                                cout << "Enemy Defeated!";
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
                        int playerPartX = playerX + r;
                        int playerPartY = playerY + c;
                        if (bossBulletX[i] == playerPartX && bossBulletY[i] == playerPartY)
                        {
                            lives--;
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
    lives = 3;
    system("Color 03");
    system("cls");
    printTable();
    initializeGrid();
    initializeBullets();
    printEntity(playerX, playerY, playerShape, 2);

    while (lives > 0 && bossEnemyHealth > 0)
    {
        if (GetAsyncKeyState(VK_LEFT))
        {

            movePlayerLeft();
        }
        if (GetAsyncKeyState(VK_RIGHT))
        {

            movePlayerRight();
        }
        if (GetAsyncKeyState(VK_DOWN))
        {

            movePlayerDown();
        }
        if (GetAsyncKeyState(VK_UP))
        {

            movePlayerUp();
        }
        if (GetAsyncKeyState(VK_SPACE))
        {

            firing();
        }
        moveBullet();

        eraseBossBullet();
        bossFiring();
        bossbulletMove();
        checkPlayerBulletWithEnemy();

        checkEnemyWithPlayerAndBullets();

        drawBossBullet();

        printBoss();
        printBossScore();
        if (lives <= 0)
        {
            gotoxy(100, 50);
            cout << "Game Over " << endl;
            break;
        }
        if (bossEnemyHealth == 0)
        {
            gotoxy(50, 20);
            cout << "Congratulations " << endl;
        }

        Sleep(50);
    }
}
void printBossScore()
{
    gotoxy(100, 4);
    cout << "Score : " << score;
    gotoxy(100, 5);
    cout << "Boss health : " << bossEnemyHealth;
    gotoxy(100, 6);
    cout << "Player chances : " << lives;
}
void printTable()
{
    cout << R"( 
 ____________________________________________________________________________________
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|                                                                                   |
|___________________________________________________________________________________|
    )";
    cout << endl;
}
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

void printMenu()
{
    gotoxy(10, 20);
    cout << "Enter one of the following options : " << endl;
    gotoxy(10, 21);
    cout << "1.Start the Game for level one " << endl;
    gotoxy(10, 22);
    cout << "2.Go to level 2 ." << endl;
    gotoxy(10, 23);
    cout << "3.About the Game " << endl;
    gotoxy(10, 24);
    cout << "4.Exit " << endl;
}
void cursorHide()
{
    HANDLE hStdOut = NULL;
    CONSOLE_CURSOR_INFO curInfo;
    hStdOut = GetStdHandle(STD_OUTPUT_HANDLE);
    GetConsoleCursorInfo(hStdOut, &curInfo);
    curInfo.bVisible = FALSE;
    SetConsoleCursorInfo(hStdOut, &curInfo);
}
void aboutGame()
{
    gotoxy(2,30);
    cout << "Game Levels :" << endl;
        gotoxy(2,31);

    cout << "There are two levels of game : " << endl;
        gotoxy(2,32);

    cout << "Level 1: " << endl;
        gotoxy(2,33);

    cout << "There are three enemies which through bullets from the bottom to the player ." << endl;
        gotoxy(2,34);

    cout << "When pplayer hit by the bullet it lose its chance and remaining will be 2 chances  ."<<endl<<"Only three chances for player " << endl;
    cout << "There is only one player which ejects bullet to the enemies and decreament their health ."<<endl<<"All the enemies will be finished after lose their health ." << endl;
    cout << "Level 2: " << endl;
    cout << "There is a boss which have high health and same issue " << endl;
    cout << "You can control the moment of player by the control keys " << endl;
    gotoxy(2,36);
}
void printLogo()
{
    gotoxy(20,5);
    cout << R"(
    
 ____  _____    _  _____ _   _  __        ___    ____  
|  _ \| ____|  / \|_   _| | | | \ \      / / \  |  _ \ 
| | | |  _|   / _ \ | | | |_| |  \ \ /\ / / _ \ | |_) |
| |_| | |___ / ___ \| | |  _  |   \ V  V / ___ \|  _ < 
|____/|_____/_/   \_\_| |_| |_|    \_/\_/_/   \_\_| \_\    
    

    
    
    
    )";
}
void printLevel2()
{
    system("cls");
    system("Color 02");
    gotoxy(30,10);
    cout<<R"(
    
    
    __        _______ _     ____ ___  __  __ _____   _____ ___   
    \ \      / / ____| |   / ___/ _ \|  \/  | ____| |_   _/ _ \  
     \ \ /\ / /|  _| | |  | |  | | | | |\/| |  _|     | || | | | 
      \ V  V / | |___| |__| |__| |_| | |  | | |___    | || |_| | 
       \_/\_/  |_____|_____\____\___/|_|  |_|_____|   |_| \___/



     _     _______     _______ _       _______        _____   
    | |   | ____\ \   / / ____| |     |_   _\ \      / / _ \  
    | |   |  _|  \ \ / /|  _| | |       | |  \ \ /\ / / | | | 
    | |___| |___  \ V / | |___| |___    | |   \ V  V /| |_| | 
    |_____|_____|  \_/  |_____|_____|   |_|    \_/\_/  \___/  
    
    
    
    )";
    Sleep(10000);
}