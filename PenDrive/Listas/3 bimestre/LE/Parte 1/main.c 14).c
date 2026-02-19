#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[]) {
	int n[5][5], cont1, cont2;
	
	for(cont1=0; cont1 < 5; cont1++){
		for (cont2=0;cont2<5;cont2++){
			if (cont1==cont2){
				n[cont1][cont2] = 1;
			} else {
				n[cont1][cont2] = 0;
			}
			
		}
	}
	
		
	for(cont1=0; cont1 < 5; cont1++){
		for (cont2=0;cont2<5;cont2++){
			printf ("%i\n", n[cont1][cont2]);
		}
	}
	
	
	return 0;
}
