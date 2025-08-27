#include <iostream>
using namespace std;
long fibonan(int num);
main()
{
    int num;
    int num1 = 0, num2 = 1;
    long result;
    cout << "Enter a number : ";
    cin >> num;

    cout << num1 << "," ;
    result = fibonan(num);
    cout << result;

    // 0,1,1,2,3,5,8
}
long fibonan(int num)
{

    int num1 = 0;
    int num2 = 1;
    int result ;

    for (int i = 1; i <= num - 2; i++)
    {
        result = num1 + num2;
        cout << result << "," << endl;
        num2 = result;
        num1 = num2;
        
    }
}