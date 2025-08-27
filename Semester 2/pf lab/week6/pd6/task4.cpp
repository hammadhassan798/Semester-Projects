#include<iostream>
using namespace std;
string amount(string code,int minutes,string state);
main(){
    string code;
    int minutes;
    string state; 
    string result;
    cout<<"Enter the service code (R/r for regular ,p/P for premimum): ";
    cin>>code;
    cout<<"Enter the time of the cell (D/d for day ,N/n for night ): ";
    cin>>state;
    cout<<"Enter the number of minutes used : ";
    cin>>minutes;
    result=amount(code,minutes,state);
    
    cout<<result;
}
string amount(string code,int minutes,string state){
    float charges=0,total=0;
    float preprice;
    string type;
    if((code=="r" || code=="R")){
        if(minutes<51){
            charges=10;
            total=charges;
            
        }
        else if(minutes>50)
        {
            charges=0.20;
            total=(charges*minutes)+10;
        }
        type="regular";
    }
    if(code =="p" || code == "P")
    {
        if((state=="N" || state=="n")&&(minutes <101)){
            charges=25.00;
            total=charges;
        }
        else if((state=="n"|| state=="N")&&(minutes>100)){
            charges=25.00;
            total=charges+(minutes*0.05);
        }
          else if((state=="d"|| state=="D")&&(minutes<76)){
            charges=25.00;
            total=charges;        }
    
         else if((state=="d"|| state=="D")&&(minutes>75)){
             charges=25.00;
             total=(minutes*0.10)+charges;
         }
         else
         {
             cout<<"You entered worng key ";
         }
         type="Premimun";
    }
    return "Service type : " + type + "\n"+" Total Minutes Used : " +to_string(minutes)+ "minutes \n" + " Amount Due : " + " $ "+ to_string(total);  ;
}

