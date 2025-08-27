def over(balls):
    final=balls//6
    return final
def ball(balls):
     bol=balls%6
     return bol
    
   
balls=int(input("Enter the number of balls : "))
print(over(balls),".",ball(balls))
    