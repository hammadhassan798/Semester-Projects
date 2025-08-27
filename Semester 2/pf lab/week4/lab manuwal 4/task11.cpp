#include <iostream> 
using namespace std;
void identity(string a);
main(){
string name;
cout<<"Enter your name :";
cin>>name;
identity(name);
}
void identity(string a )
{
int x=1;
while(x==1){
cout<<a;
}
}