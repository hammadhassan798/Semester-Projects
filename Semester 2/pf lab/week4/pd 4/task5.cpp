#include<iostream>
using namespace std;
int position(int a,int b);//prototype
int main()//,main function
	{
//initializaiton
	int x;
	int y;
	cout<<"Enter your position: ";
	cin>>x;
	cout<<"Enter your friend position : ";
	cin>>y;
//calling funcion
	position(x,y);
	}


   int position(int a ,int b)//definition
	{
		int result;
		result=b-a;
		if(result<=6)
		{
		cout<<"true";
		}
		if(result>6)
		{
		cout<<"false";
		}	


}