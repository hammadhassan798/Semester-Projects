#include <iostream>
#include <fstream>
using namespace std;
void loadData()
{
    int matr1[2][2];
    ofstream file("myfile1.txt");
    for (int i = 0; i < 2; i++)
    {
        for (int j = 0; j < 2; j++)
        {
            matr1[i][j] = 2;
            file << matr1[i][j] << " ";
        }
        file << endl;
    }
    file.close();

    int mat2[2][2];
    ifstream file1("myfile1.txt");
    for (int i = 0; i < 2; i++)
    {
        for (int j = 0; j < 2; j++)
        {
            file1 >> mat2[i][j];
        }
    }
    file1.close();
    int mat3[2][2] = {{3, 3}, {3, 3}};
    int result[2][2] = {0};
    for (int i = 0; i < 2; i++)
    {
        for (int j = 0; j < 2; j++)
        {
            for (int k = 0; k < 2; k++)
            {
                result[i][j] += mat2[i][k] * mat3[k][j];
            }
        }
    }
    for(int i=0;i<2;i++)
    {
        for(int j=0;j<2;j++)
        {
            cout<<result[i][j]<<" ";
        }
        cout<<endl;
    }
}
main()
{
    loadData();
}