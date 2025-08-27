#include <iostream>
using namespace std;
int perc(int num);
main()
{
    int p1 = 0, p2 = 0, p3 = 0, p4 = 0, p5 = 0, number, num;
    float perc;
    cout << "Enter number : ";
    cin >> number;
    for (int i = 1; i <= number; i++)
    {
        cout << "Enter " << i << "number : ";
        cin >> num;

        if (num > 1 && num < 1000)
        {
            if (num > 1 && num < 200)
            {
                p1++;
            }
            if (num >= 200 && num < 400)
            {
                p2++;
            }
            if (num >= 400 && num < 600)
            {
                p3++;
            }
            if (num >= 600 && num < 800)
            {
                p4++;
            }
            if (num >= 800)
            {
                p5++;
            }
        }
    }
    float perc1 = (p1 * 100.0) / number;
    float perc2 = (p2 * 100.0) / number;
    float perc3 = (p3 * 100.0) / number;
    float perc4 = (p4 * 100.0) / number;
    float perc5 = (p5 * 100.0) / number;
    cout << number << endl;
    cout << perc1<<" % " << endl;
    cout << perc2<<" % " << endl;
    cout << perc3<<" % " << endl;
    cout << perc4<<" % " << endl;
    cout << perc5<<" % " << endl;
}
