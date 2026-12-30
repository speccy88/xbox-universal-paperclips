# Factory scene assets

The game uses nine WebP scene sheets and three transparent animated GIFs. The first five additional sheets were encoded with cwebp at quality 89 and island.webp at quality 91. The source prompts for those sheets are in `scenes.json`. The canvas renderer in `../dist/skyline.js` draws the surrounding buildings. The room layouts, atlas selection and walking speeds are defined in `../dist/cinema.js`.

The Canvas renderer in `../dist/traffic.js` moves cargo and vehicles along isometric roads. It uses a clock that stops when the line is idle.

## Walking animations

Run the following from this directory with Node.js, librsvg's rsvg-convert and ImageMagick 7 on the command path.

```sh
node dog.mjs
node spider.mjs
node cyborg.mjs
cp dog.gif spider.gif cyborg.gif ../dist/
```

The sprites face right. Each loop lasts 1.2 seconds and has 24 frames. During one loop the dog advances 47.5% of its width, the spider 20%, and the cyborg 148/240 of its width. Each foot follows a separate ground contact and return path.
