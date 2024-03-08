const gulp = require('gulp')

gulp.task('move-js', function () {
  return gulp.src([

    './node_modules/@popperjs/core/dist/umd/popper.min.js'
  ])
    .pipe(gulp.dest('./wwwroot/js/'))
})

gulp.task('default', gulp.series('move-js'))
