const fs = require('fs');
const path = require('path');
const { execSync } = require('child_process');

const TEMPLATES_DIR = __dirname;
const COMPILED_DIR = path.join(TEMPLATES_DIR, 'Compiled');
const IGNORE_DIRS = ['node_modules', 'Compiled', 'Layouts', '.git'];

function ensureCompiledDir() {
    if (!fs.existsSync(COMPILED_DIR)) {
        fs.mkdirSync(COMPILED_DIR, { recursive: true });
    }
}

function findMjmlFiles(dir, files = []) {
    const items = fs.readdirSync(dir);
    
    for (const item of items) {
        const fullPath = path.join(dir, item);
        const stat = fs.statSync(fullPath);
        
        if (stat.isDirectory()) {
            if (!IGNORE_DIRS.includes(item)) {
                findMjmlFiles(fullPath, files);
            }
        } else if (item.endsWith('.mjml')) {
            files.push(fullPath);
        }
    }
    
    return files;
}

function compileTemplate(mjmlPath) {
    const baseName = path.basename(mjmlPath, '.mjml');
    const outputPath = path.join(COMPILED_DIR, `${baseName}.html`);
    const relativePath = path.relative(TEMPLATES_DIR, mjmlPath);
    
    console.log(`Compiling: ${relativePath}`);
    
    try {
        execSync(`mjml "${mjmlPath}" -o "${outputPath}"`, {
            stdio: ['inherit', 'inherit', 'inherit']
        });
        console.log(`✓ Generated: Compiled/${baseName}.html`);
        return true;
    } catch (error) {
        console.error(`✗ Failed: ${relativePath}`);
        return false;
    }
}

function main() {
    console.log('========================================');
    console.log('  EzTrip Email Templates Builder');
    console.log('========================================');
    console.log();
    
    ensureCompiledDir();
    
    const mjmlFiles = findMjmlFiles(TEMPLATES_DIR);
    
    if (mjmlFiles.length === 0) {
        console.log('No .mjml files found.');
        process.exit(0);
    }
    
    console.log(`Found ${mjmlFiles.length} template(s):`);
    mjmlFiles.forEach((file, i) => {
        const relative = path.relative(TEMPLATES_DIR, file);
        console.log(`  ${i + 1}. ${relative}`);
    });
    console.log();
    
    let successCount = 0;
    let failCount = 0;
    
    for (const file of mjmlFiles) {
        const success = compileTemplate(file);
        if (success) successCount++;
        else failCount++;
        console.log();
    }
    
    console.log('========================================');
    console.log(`  Results: ${successCount} OK, ${failCount} failed`);
    console.log('========================================');
    
    if (failCount > 0) {
        process.exit(1);
    }
}

main();
