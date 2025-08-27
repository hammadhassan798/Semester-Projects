#include <iostream>
#include <fstream>
using namespace std;
void load(double &number1, double &number2, const string &file);
void store(double sum, double difference, double product, double quotiant, const string fileName);

int main()
{
    double num1, num2;

    string inputFileName, outputFileName;
    cout << "Enter the input file name: ";
    cin >> inputFileName;
    cout << "Enter the output file name: ";
    cin >> outputFileName;

    load(num1, num2, inputFileName);
    double sum;
    double difference;

    double product;
    double quotiant;
    sum = num1 + num2;
    difference = num1 - num2;
    product = num1 * num2;
    quotiant = (num2 != 0) ? num1 / num2 : 0;
    store(sum, difference, product, quotiant, outputFileName);

    cout << "Calculations completed and results stored in " << outputFileName << endl;
}
void load(double &number1, double &number2, const string &file)
{
    fstream fil;
    int number;
    fil.open(file, ios::in);
    fil >> number1;
    fil >> number2;
    fil.close();
}
void store(double sum, double difference, double product, double quotiant, const string fileName)
{
    fstream file;
    file.open(fileName, ios::out);
    file << "Sum :" << sum << endl;
    file << "Differenc : " << difference << endl;
    file << "product : " << product << endl;
    if (quotiant != 0)
    {
        file << "quotiant" << quotiant << endl;
    }
    file.close();
}