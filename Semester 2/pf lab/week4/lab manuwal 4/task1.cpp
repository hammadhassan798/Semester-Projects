#include <iostream> 
using namespace std;
void amountoffuel(int);

 main() {
int distance;
cout<<"Enter the distance:";
cin>>distance;
amountoffuel(distance);
}
void amountoffuel(int a)
{
int result;
result=10*a;
cout<<"Fuel needed:"<<result;
}