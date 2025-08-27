#include <iostream>
#include <fstream>
using namespace std;

void load(int numbers[], int &size, const string &fileName) {
    fstream file;
    file.open(fileName, ios::in);

    if (!file) {
        cerr << "Error: Unable to open input file!" << endl;
        exit(1);
    }

    size = 0; 
    while (file >> numbers[size]) {
        size++; 
    }

    file.close();
}

main() {
    const int MAX_SIZE = 100; 
    int numbers[MAX_SIZE];
    int size;

   
    load(numbers, size, "data.txt");

    
    int sumEven = 0;
    int sumOdd = 0;
    for (int i = 0; i < size; i++) {
        if (numbers[i] % 2 == 0) {
            sumEven += numbers[i];
        } else {
            sumOdd += numbers[i];
        }
    }

    
    cout << "Sum of Even Numbers = " << sumEven << endl;
    cout << "Sum of Odd Numbers = " << sumOdd << endl;

}
