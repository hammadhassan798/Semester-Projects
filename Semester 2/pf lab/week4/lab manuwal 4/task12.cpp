#include <iostream> 
using namespace std;
void discount(string d,float a);
main(){
	string day;
	cout<<"Enter the day of purchase:";
	cin>> day;
	float amount;
	cout<<"Enter the total purchase amount :";
	cin>>amount;
	discount(day,amount);
	}
	void discount(string d,float a)
	{
	if(d=="sunday")
	{
	int result;
	result =a*0.1;
	int rem;
	rem=a-result;
	cout<<"Your payable amount is :"<<rem;

	}
	if(d!="sunday")
	{
	int res=a*0.05;
	int rem=a-res;
	cout<<"Yout payable amount is :"<<rem;
	}
	}
