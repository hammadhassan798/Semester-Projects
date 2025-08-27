#include <iostream>
using namespace std;
int pilesCube(int m);
main()
{
    int m;
    cout << "Enter the total volume : ";
    cin >> m;
    int resuly = pilesCube(m);
    cout << resuly;
}
int pilesCube(int m)
{
    int n = 1;
    int volume = 0, result;
    while (volume < m)
    {
        volume += (n * n * n);
        if (volume == m) // check volume if comes to original
        {
            return n;
        }
        n++;
    }
    return -1;
}