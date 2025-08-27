#include <iostream>
#include <windows.h>
#include <conio.h>
#include <cstdlib>
#include <ctime>
using namespace std;

void gotoxy(int x, int y);
void printTable();
void printEntity(int x, int y, const string entity[], int rows);
void eraseEntity(int x, int y, const string entity[], int rows);
void moveEnemy1();
void moveEnemy2();
void moveEnemy3();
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

const int maxWidth = 80;
const int maxHeight = 25;
char grid[maxWidth][maxHeight];

int lives=3;
int score = 0;

const int maxBullets = 10;
int bulletX[maxBullets];
int bulletY[maxBullets];
bool bulletActive[maxBullets];

const int maxEnemyBullets = 5;
int enemyBulletX[3][maxEnemyBullets];
int enemyBulletY[3][maxEnemyBullets];
bool enemyBulletActive[3][maxEnemyBullets];

int enemyX = 3, enemyY = 3;
bool state1 = false;
int enemyX2 = 72, enemyY2 = 7;
bool state2 = false;
bool state3 = false;
int enemyX3 = 40, enemyY3 = 5;
int playerX = 20, playerY = 23;

int enemy1Health = 20, enemy2Health = 20, enemy3Health = 20;

const string enemyShape[] = {
    "  (**)  ",
    " || || "};

const string playerShape[] = {
    "  {oo}  ",
    " // \\\\ "};

void updateGrid(int x, int y, const string entity[], int rows, char symbol);
bool isCollision(int x, int y, const string entity[], int rows);

main()
{
    system("Color 03");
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
            gameOver();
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
}

void gotoxy(int x, int y)
{
    COORD coordinates;
    coordinates.X = x;
    coordinates.Y = y;
    SetConsoleCursorPosition(GetStdHandle(STD_OUTPUT_HANDLE), coordinates);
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
    if (playerY > 3 && grid[playerX][playerY - 1] == ' ') // Check if player can move up
    {
        eraseEntity(playerX, playerY, playerShape, 2); // Erase the player from the current position
        playerY--;                                     // Move the player up by decreasing the Y-coordinate
        printEntity(playerX, playerY, playerShape, 2); // Print the player at the new position
    }
}

void movePlayerDown()
{
    if (playerY + 2 < maxHeight && grid[playerX][playerY + 2] == ' ') // Check if player can move down
    {
        eraseEntity(playerX, playerY, playerShape, 2); // Erase the player from the current position
        playerY++;                                     // Move the player down by increasing the Y-coordinate
        printEntity(playerX, playerY, playerShape, 2); // Print the player at the new position
    }
}
void moveEnemy1()
{
    int dir = rand() % 4;
    switch (dir)
    {
    case 0:
        if (enemyY > 3)
            enemyY--;
        break;
    case 1:
        if (enemyY < maxHeight - 2)
            enemyY++;
        break;
    case 2:
        if (enemyX > 3)
            enemyX--;
        break;
    case 3:
        if (enemyX < maxHeight - 8)
            enemyX++;
        break;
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

// Add movement for enemy 3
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
                        
                        gameOver();
                        return;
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
// Update moveBullet to handle collisions with all enemies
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
                // Check collision  enemy 1
                if (bulletX[i] >= enemyX && bulletX[i] < enemyX + 8 &&
                    bulletY[i] >= enemyY && bulletY[i] < enemyY + 2)
                {
                    bulletActive[i] = false;
                    enemy1Health--;
                    score += 1;
                    if (enemy1Health <= 0)
                    {

                        eraseEntity(enemyX, enemyY, enemyShape, 2);
                    }
                }
                // Check collision with enemy 2
                else if (bulletX[i] >= enemyX2 && bulletX[i] < enemyX2 + 8 &&
                         bulletY[i] >= enemyY2 && bulletY[i] < enemyY2 + 2)
                {
                    bulletActive[i] = false;
                    enemy2Health--;
                    score += 1;
                    if (enemy2Health <= 0)
                    {

                        eraseEntity(enemyX2, enemyY2, enemyShape, 2);
                    }
                }
                // Check collision with enemy 3
                else if (bulletX[i] >= enemyX3 && bulletX[i] < enemyX3 + 8 &&
                         bulletY[i] >= enemyY3 && bulletY[i] < enemyY3 + 2)
                {
                    bulletActive[i] = false;
                    enemy3Health--;
                    score += 1;

                    if (enemy3Health <= 0)
                    {

                        eraseEntity(enemyX3, enemyY3, enemyShape, 2);
                    }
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

// Detect collision between player and enemies
bool isPlayerHit()
{
    if ((playerX >= enemyX && playerX < enemyX + 8 &&
         playerY >= enemyY && playerY < enemyY + 2 && enemy1Health > 0) ||
        (playerX >= enemyX2 && playerX < enemyX2 + 8 &&
         playerY >= enemyY2 && playerY < enemyY2 + 2 && enemy2Health > 0) ||
        (playerX >= enemyX3 && playerX < enemyX3 + 8 &&
         playerY >= enemyY3 && playerY < enemyY3 + 2 && enemy3Health > 0))
    {
        return true;
    }
    return false;
}

// Game Over logic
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
            enemyX3 = 10;
            enemyY3 = 5;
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
