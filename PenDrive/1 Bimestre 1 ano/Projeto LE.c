#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[])
{
    float n1, r, b, h, l, A, V;
    
    printf ("Area de um circulo: 1\n");
    printf ("Area de um triangulo: 2\n");
    printf ("Area de um retangulo: 3\n");          
    printf ("Volume de um cilindro: 4\n");
    printf ("Volume de um cone: 5\n");
    printf ("Volume de uma esfera: 6\n");
    scanf ("%f", &n1);
    
    if (n1==1){
       printf ("Digite o valor do raio, em cm:\n");
       scanf ("%f", &r);                                     
       A = 3.1415*(r*r);
       printf ("Area do circulo:%fcm\n", A);
       }
       
       else
          if (n1==2){
            printf ("Digite o valor da base, em cm:\n");
            scanf ("%f", &b);
			
			
			
            if (b<0){
            	printf("numero negativo");
            }
    
            else
			
						
            printf ("Digite o valor da altura, em cm:\n");
            scanf ("%f", &h);
			
			if (h<0){
            	printf("numero negativo");
            }
            else
            
            A = (b*h)/2;
            printf ("Area do triangulo:%fcm\n", A);
			
		}
    
        
            else
                   if (n1==3){
                 printf ("Digite o valor da largura, em cm:\n");
                 scanf ("%f", &l);
                 printf ("Digite o valor da altura, em cm: \n");
                 scanf ("%f", &h);
                 A= (l*h);
                 printf ("Area do retangulo:%fcm\n", A);
                 }
                 else
                               if (n1==4){
                          printf ("Digite o valor da raio, em cm:\n");
                          scanf ("%f", &r);
                          printf ("Digite o valor da altura, em cm: \n");
                          scanf ("%f", &h);
                          V= 3.1415*(r*r)*h;
                          printf ("Volume do cilindro:%fcm\n", V);
                          }
                          else
                                        if (n1==5){
                                  printf ("Digite o valor da raio, em cm:\n");
                                  scanf ("%f", &r);
                                  printf ("Digite o valor da altura, em cm: \n");
                                  scanf ("%f", &h);
                                  V= (1./3)*3.1415*(r*r)*h;
                                  printf ("Volume do cone:%fcm\n", V);
                                  }
                                  else
                                                     if (n1==6){
                                                  printf ("Digite o valor da raio, em cm:\n");
                                                  scanf ("%f", &r);
                                                  printf ("Digite o valor da altura, em cm: \n");
                                                  scanf ("%f", &h);
                                                  V= 3.1415*(r*r*r)*h*(4/3);
                                                  printf ("Volume do cone:%fcm\n", V);
                                                  }
                                 }
                          
                 
                   
       




 

 
