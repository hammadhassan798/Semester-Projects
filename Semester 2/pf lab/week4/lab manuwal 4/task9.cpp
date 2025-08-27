#include <iostream> 
using namespace std;
void amountfuel(float d);
main(){
	float distance;
 	cout<<"Enter a distance :";
	cin>>distance;
	amountfuel(distance);
      
}
	void amountfuel(float d)
{
	float fuel;
	
	fuel=10*d;
if(fuel>=100){
	cout<<"Fuel needed s :"<<fuel;
}
if(fuel<100)
{
cout<<"100";
}
}