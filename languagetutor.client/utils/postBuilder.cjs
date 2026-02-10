const fs = require('fs');
const path = require('path');

const filePath = path.join(__dirname, '../dist/index.html');

// List of replacements: oldValue -> newValue
const replacements = [
  { oldValue: '"/biblelearn.png"', newValue: '"/tutor/biblelearn.png"' },
  { oldValue: '"https://localhost:7001"', newValue: '""' },
  { oldValue: 'tutorPath = ""', newValue: 'tutorPath = "/tutor"' },
  { oldValue: '"/assets/', newValue: '"/tutor/assets/' },
];

fs.readFile(filePath, 'utf8', (err, data) => {
  if (err) {
    console.error('Error reading file:' + filePath, err);
    return;
  }

  let updatedContent = data;

  for (const { oldValue, newValue } of replacements) {
    updatedContent = updatedContent.split(oldValue).join(newValue);
  }

  fs.writeFile(filePath, updatedContent, 'utf8', err => {
    if (err) {
      console.error('Error writing file:' + filePath, err);
      return;
    }
    console.log('index.html updated successfully.');
  });
});
