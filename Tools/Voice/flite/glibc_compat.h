/* glibc_compat.h - included first in every file of the Linux build (build_linux.sh -include).
 * The clustergen voices (slt and the .flitevox ones) call exp, log and pow, which glibc 2.29
 * versioned anew; without this the library would need glibc 2.29 or later. These pin the old
 * versions, so it still needs only GLIBC_2.14 (any reasonably modern distro). */
#if defined(__linux__) && defined(__x86_64__)
__asm__(".symver exp,exp@GLIBC_2.2.5");
__asm__(".symver log,log@GLIBC_2.2.5");
__asm__(".symver pow,pow@GLIBC_2.2.5");
#endif
