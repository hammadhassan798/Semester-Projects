#include <iostream>
#include <fstream>
using namespace std;
void load(string &numbers, const string &fileName)
{
    fstream file;
    file.open(fileName, ios::in);
    for (int i = 0; numbers[i] != '\0'; i++)
    {
        file >> numbers[i];
    }
    file.close();
}
void store(string &sqaure, const string &fileName)
{
    fstream file;
    file.open(fileName, ios::out);

    file << sqaure << endl;

    file.close();
}
main()
{
    string number;
    string inputFileName, outputFileName;
    cout << "Enter the input file name: ";
    cin >> inputFileName;
    cout << "Enter the output file name: ";
    cin >> outputFileName;

    load(number, inputFileName);
    string squr = "";
    for (int i = 0; number[i] != '\0'; i++)
    {
        int num = number[i] - '0';
        squr += to_string(num * num);
        if (number[i + 1]!= '\0')
        {
            squr += " ";
        }
    }
    store(squr,outputFileName);

}