#include <iostream>
#include <windows.h>
#include <ctime>

using namespace std;

void gotoxy(int x, int y);
char getCharAtxy(short int x, short int y);
void printMaze();
void printPlayer();
void erasePlayer();
void movePlayerLeft();
void movePlayerRight();
void movePlayerUp();
void movePlayerDown();
void printEnemy(int ex, int ey);
void eraseEnemy(int ex, int ey);
void moveEnemyRandomly(int &ex, int &ey, string &state);
void playerFood();
void checkCollision();
void printScore();

int playerX = 9, playerY = 12;
int enemy1X = 4, enemy1Y = 2, enemy2X = 33, enemy2Y = 2, enemy3X = 5, enemy3Y = 12;
int foodX = 5, foodY = 5;
int score = 0;
int lives = 3;  // Number of lives
string enemy1State = "right", enemy2State = "left", enemy3State = "up";

// Define boundaries for movement based on maze dimensions
const int LEFT_BOUNDARY = 4;
const int RIGHT_BOUNDARY = 70;
const int TOP_BOUNDARY = 2;
const int BOTTOM_BOUNDARY = 20;

int main() {
    srand(static_cast<unsigned int>(time(0))); // Seed the random number generator
    system("cls");
    system("Color 01");
    printMaze();

    while (lives > 0) {
        gotoxy(0, 30);
        cout << "You have " << lives << " lives left.";

        printPlayer();

        // Move enemies and check for collisions after each move
        moveEnemyRandomly(enemy1X, enemy1Y, enemy1State);
        checkCollision();
        
        moveEnemyRandomly(enemy2X, enemy2Y, enemy2State);
        checkCollision();
        
        moveEnemyRandomly(enemy3X, enemy3Y, enemy3State);
        checkCollision();

        playerFood();
        printScore();

        // Move player based on key input
        if (GetAsyncKeyState(VK_LEFT)) movePlayerLeft();
        if (GetAsyncKeyState(VK_RIGHT)) movePlayerRight();
        if (GetAsyncKeyState(VK_DOWN)) movePlayerDown();
        if (GetAsyncKeyState(VK_UP)) movePlayerUp();

        Sleep(50);
    }

    // Game over message after all lives are lost
    gotoxy(20, 15);
    system("Color 05");
    cout << "Game Over! Final Score: " << score;
    gotoxy(0, 25);
    return 0;
}

void checkCollision() {
    if ((playerX == enemy1X && playerY == enemy1Y) || 
        (playerX == enemy2X && playerY == enemy2Y) || 
        (playerX == enemy3X && playerY == enemy3Y)) {        
        lives--;  // Decrement a life

        // Reset player position if lives are left
        if (lives > 0) {
            erasePlayer();
            playerX = 9;
            playerY = 12;
            printPlayer();
        }
    }
}

// Remaining functions stay the same...
// (printMaze, gotoxy, movePlayer functions, printScore, etc.)


void gotoxy(int x, int y) {
    COORD coordinates;
    coordinates.X = x;
    coordinates.Y = y;
    SetConsoleCursorPosition(GetStdHandle(STD_OUTPUT_HANDLE), coordinates);
}

char getCharAtxy(short int x, short int y) {
    CHAR_INFO ci;
    COORD xy = {0, 0};
    SMALL_RECT rect = {x, y, x, y};
    COORD coordBufSize = {1, 1};
    return ReadConsoleOutput(GetStdHandle(STD_OUTPUT_HANDLE), &ci, coordBufSize, xy, &rect) ? ci.Char.AsciiChar : ' ';
}

void printMaze() {
    cout << R"(
######################################################################################
||                                                                                ||
||       %%%%%%%%%%%%%             %%%%%%%%%%       |%|       %%%%   ...........  ||
||     ....|&&|   |&&|  .  |%|      |&|  .......... |&|        |%|   ......       ||
||   ...   |&&|   |&&|   . |%|..   ....    |&| .....|&|        |%|   ...........  ||
||     .   %%%%%%%%%%%  .  |%|..    %%%%%%%%%%                %%%%    ............||
||         |%|          .  |%|..                   |%|     ...............        ||
||   ...    %%%%%%%%%%   . |%|..    %%%%%%%        |%|        %%%%   .........    ||
||     .........    |%|   .............          |%| .....     |%|         |%|    ||
||                  |%|  ..........   |%|  |%|    ..................       |%|    ||
||    |%| |%|%%%|%|  |%|   |%|             |%|     ......................  |%|    ||
||    |%| |%|   |%|        %%%%%%%%%%      |%|  .....................      |%|    ||
||    |%| |%|   |%|   ...........  |%|    %%%%      ............           |%|    ||
||       ..................        |%|           |%|            .............     ||
||    |%| %%%%%%%%%   .....................      %%%%%%%     |%|          %%%%%   ||
||        ..........     ...........             |%| ...............     ......   ||
||         ......        ...............................................          ||
||   |%|  |%|   |%|        %%%%%%%%%%     |%|    |%|       |%| %%% ............   ||
||   |%|  |%|   |%|               |%|    %%%%%   |%|       |%|       .............||
||   |%|       .................. |%|      .....................................  ||
||   |%|   %%%%%%%%%%%%%          |%|%%%%%%      |%|     ............     %%%%%   ||
||   ......%%%%%%   ................             |%|  ......................      ||
||    ........................................................................... ||
######################################################################################
    )";
}

void printPlayer() {
    gotoxy(playerX, playerY);
    cout << "P";
}

void erasePlayer() {
    gotoxy(playerX, playerY);
    cout << " ";
}

void movePlayerLeft() {
    char nextChar = getCharAtxy(playerX - 1, playerY);
    if (playerX > LEFT_BOUNDARY && (nextChar == ' '|| nextChar=='*' || nextChar=='G')) {
        erasePlayer();
        playerX--;
        printPlayer();
    }
}



void movePlayerRight() {
    char nextChar = getCharAtxy(playerX + 1, playerY);
    if (playerX < RIGHT_BOUNDARY && (nextChar == ' '|| nextChar=='*'|| nextChar=='G')) {
        erasePlayer();
        playerX++;
        printPlayer();
    }
}

void movePlayerUp() {
    char nextChar = getCharAtxy(playerX, playerY-1);
    if (playerY > TOP_BOUNDARY &&( nextChar == ' '|| nextChar=='*'|| nextChar=='G')) {
        erasePlayer();
        playerY--;
        printPlayer();
    }
}

void movePlayerDown() {
    char nextChar = getCharAtxy(playerX, playerY+1);
    if (playerY < BOTTOM_BOUNDARY && (nextChar == ' '|| nextChar=='*'|| nextChar=='G')) {
        erasePlayer();
        playerY++;
        printPlayer();
    }
}

void printEnemy(int ex, int ey) {
    gotoxy(ex, ey);
    cout << "G";
}

void eraseEnemy(int ex, int ey) {
    gotoxy(ex, ey);
    cout << " ";
}


  void moveEnemyRandomly(int &ex, int &ey, string &state) {
    eraseEnemy(ex, ey);

    // Randomize direction if the enemy reaches the boundary or can't move
    if ((state == "right" && (ex + 1 >= RIGHT_BOUNDARY || (getCharAtxy(ex + 1, ey) != ' ' && getCharAtxy(ex + 1, ey) != 'P'))) ||
        (state == "left" && (ex - 1 <= LEFT_BOUNDARY || (getCharAtxy(ex - 1, ey) != ' ' && getCharAtxy(ex - 1, ey) != 'P'))) ||
        (state == "up" && (ey - 1 <= TOP_BOUNDARY || (getCharAtxy(ex, ey - 1) != ' ' && getCharAtxy(ex, ey - 1) != 'P'))) ||
        (state == "down" && (ey + 1 >= BOTTOM_BOUNDARY || (getCharAtxy(ex, ey + 1) != ' ' && getCharAtxy(ex, ey + 1) != 'P')))) {
        
        int direction = rand() % 4;
        if (direction == 0) state = "right";
        else if (direction == 1) state = "left";
        else if (direction == 2) state = "up";
        else if (direction == 3) state = "down";
    }

    // Move the enemy in the chosen direction if the path is clear or contains the player
    if (state == "right" && ex + 1 < RIGHT_BOUNDARY && (getCharAtxy(ex + 1, ey) == ' ' || getCharAtxy(ex + 1, ey) == 'P')) {
        ex++;
    } else if (state == "left" && ex - 1 > LEFT_BOUNDARY && (getCharAtxy(ex - 1, ey) == ' ' || getCharAtxy(ex - 1, ey) == 'P')) {
        ex--;
    } else if (state == "up" && ey - 1 > TOP_BOUNDARY && (getCharAtxy(ex, ey - 1) == ' ' || getCharAtxy(ex, ey - 1) == 'P')) {
        ey--;
    } else if (state == "down" && ey + 1 < BOTTOM_BOUNDARY && (getCharAtxy(ex, ey + 1) == ' ' || getCharAtxy(ex, ey + 1) == 'P')) {
        ey++;
    }

    printEnemy(ex, ey);
}




void playerFood() {
    gotoxy(foodX, foodY);
    cout << "*";
    if (playerX == foodX && playerY == foodY) {
        gotoxy(foodX, foodY);
        cout << " ";
        score++;
        foodX = rand() % (RIGHT_BOUNDARY - LEFT_BOUNDARY) + LEFT_BOUNDARY;
        foodY = rand() % (BOTTOM_BOUNDARY - TOP_BOUNDARY) + TOP_BOUNDARY;
    }
}

    
// void checkCollision(int playerX, int playerY, int enemyX, int enemyY) {
//     if (playerX == enemyX && playerY == enemyY) {
//         gotoxy(20, 15);
//         system("Color 05");
//         cout << "Game Over";
//         gotoxy(0, 20);
//         exit(0); // End the game if the enemy catches the player
//     }
// }



void printScore() {
    gotoxy(0, 25);
    cout << "Score: " << score;
}
