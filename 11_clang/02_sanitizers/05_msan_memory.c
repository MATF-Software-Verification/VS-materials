#include <stdio.h>
#include <stdlib.h>

int main(void) {
    int *data = malloc(5 * sizeof(int));

    if (data == NULL) {
        perror("malloc");
        return 1;
    }

    // Initialize only some elements
    data[0] = 10;
    data[1] = 20;

    // Intentionally read an uninitialized element
    int result = data[3];

    printf("Result: %d\n", result);

    free(data);
    return 0;
}

