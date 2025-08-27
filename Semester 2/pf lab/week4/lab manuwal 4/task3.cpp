#include <iostream> 
using namespace std;
void howmanystickers(int n);
 main() {
int length;
cout<<"Enter the side length of the rubiks cube :";
cin>>length;
howmanystickers(length);
}
void howmanystickers(int n)
{
int result;
result=n*n*6;
cout<<"Numbe rof stickers needed:"<<result;
}