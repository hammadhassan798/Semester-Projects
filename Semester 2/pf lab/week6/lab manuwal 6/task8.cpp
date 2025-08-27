#include<iostream>
using namespace std;
float discount(string month,string day,float amount );
main(){
    string month,day;
    float amount;
    float result;
    cout<<"Enter purchase day : ";
    cin>>day;
    cout<<"Enter purchase month : ";
    cin>>month;
    cout<<"Enter purchcse amount : ";
    cin>>amount;
    result=discount(month,day,amount);
    cout<<"Payable amount after discount : "<<result;


}
float discount(string month,string day,float amount )
{
    float payable=amount;
    if(day=="Sunday" && (month=="October" || month=="Msrch" || month=="August"))
    {
        float dis=amount*0.1;
        payable=amount-dis;
    }
    if(day=="Monday"&&(month=="November" || month=="December"))
    {
        float dis=amount *0.05;
        payable=amount-dis;
    }
    
    return payable;
}